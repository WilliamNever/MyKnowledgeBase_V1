using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace StandardLibraryForDotNetX.TasksPool.Models
{
    public abstract class PooledTaskModel_SeparateChildrenTasks<T> : IDisposable
    {
        private readonly object _locker = new object();
        private readonly Guid _id = Guid.NewGuid();
        public Guid Id { get => _id; }
        private ThreadStatus _WorkingStatus = ThreadStatus.None;
        public ThreadStatus WorkingStatus { get { lock (_locker) { return _WorkingStatus; } } }
        private readonly ILogger _logger;
        private CancellationTokenRegistration _stpRegistration;
        private readonly SemaphoreSlim _slim = new SemaphoreSlim(0, 1);

        private readonly static ConcurrentQueue<T> Seeds = new ConcurrentQueue<T>();
        public static bool IfSeedsCleared { get => Seeds.IsEmpty; }
        private Task? DistributeTask;
        private CancellationTokenSource? DistributeCTS;
        public Task? WorkingTask { get => DistributeTask; }

        public PooledTaskModel_SeparateChildrenTasks(ILogger<PooledTaskModel_SeparateChildrenTasks<T>> logger)
        {
            _logger = logger;
        }

        public static void AddSeeds(IEnumerable<T> seeds)
        {
            foreach (var seed in seeds)
            {
                Seeds.Enqueue(seed);
            }
        }
        public void ToWork()
        {
            try
            {
                _slim.Release();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

        public async Task<bool> SetupAsync(CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            if (!(WorkingStatus == ThreadStatus.None))
            {
                return false;
            }

            lock (_locker)
            {
                DistributeCTS = new CancellationTokenSource();
                DistributeTask = Task.Run(() => DistributeAsync(DistributeCTS.Token), DistributeCTS.Token);
                _stpRegistration = token.Register(() => Stop());

                _WorkingStatus = ThreadStatus.InProgress;
            }
            return await Task.FromResult(true);
        }

        private static async IAsyncEnumerable<T> GetSeedsAsyncEnumer(ConcurrentQueue<T> seedModels)
        {
            while (seedModels.TryDequeue(out var result))
            {
                yield return await Task.FromResult(result);
            }
        }

        private async Task DistributeAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    if (Seeds.IsEmpty)
                    {
                        await _slim.WaitAsync(TimeSpan.FromMinutes(5), token);
                    }
                    token.ThrowIfCancellationRequested();

                    await Parallel.ForEachAsync(GetSeedsAsyncEnumer(Seeds),
                        new ParallelOptions { MaxDegreeOfParallelism = 4, CancellationToken = token }
                        , async (seed, pToken) =>
                        {
                            await WorkingProcessAsync(seed, pToken).ConfigureAwait(false);
                            await ValueTask.CompletedTask;
                        }).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, ex.Message);
                }
            }
            lock (_locker)
            {
                if ((_WorkingStatus & ThreadStatus.Disposed) == 0)
                    _WorkingStatus = ThreadStatus.None;
            }
        }
        public virtual void Stop()
        {
            lock (_locker)
            {
                if (
                    (_WorkingStatus & ThreadStatus.Disposed) > 0
                    || (_WorkingStatus & ThreadStatus.InProgress) == 0
                    )
                {
                    return;
                }
                _WorkingStatus = ThreadStatus.Disposing;
                Clear();
            }
            
        }

        protected abstract Task WorkingProcessAsync(T seed, CancellationToken token);

        public void Dispose()
        {
            lock (_locker)
            {
                _WorkingStatus = ThreadStatus.Disposed;
            }
            Clear();
        }
        private void Clear()
        {
            DistributeCTS?.Cancel();
            _stpRegistration.Dispose();
        }
    }
}