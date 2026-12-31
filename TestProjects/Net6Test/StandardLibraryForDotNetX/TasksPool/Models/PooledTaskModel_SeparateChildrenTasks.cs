using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace StandardLibraryForDotNetX.TasksPool.Models
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T">the domain Model / Seed model</typeparam>
    /// <typeparam name="TP">the accute implement model</typeparam>
    public abstract class PooledTaskModel_SeparateChildrenTasks<T, TP> : IDisposable
        //where TP : PooledTaskModel_SeparateChildrenTasks<T, TP>
    {
        private readonly object _locker = new object();
        protected readonly Guid _id = Guid.NewGuid();
        public Guid Id { get => _id; }
        private ThreadStatus _WorkingStatus = ThreadStatus.None;
        public ThreadStatus WorkingStatus { get { lock (_locker) { return _WorkingStatus; } } }
        protected readonly ILogger<TP> _logger;
        protected readonly SemaphoreSlim _slim = new SemaphoreSlim(0, 1);

        protected readonly static ConcurrentQueue<T> Seeds = new ConcurrentQueue<T>();
        public static bool IfSeedsCleared { get => Seeds.IsEmpty; }
        private Task? DistributeTask;
        private CancellationTokenSource? DistributeCTS;
        public Task? WorkingTask { get { lock (_locker) { return DistributeTask; } } }

        public PooledTaskModel_SeparateChildrenTasks(ILogger<TP> logger)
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
        public static void AddSeed(T seed)
        {
            Seeds.Enqueue(seed);
        }

        public virtual void ToWork()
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

        public virtual async Task<bool> SetupAsync(CancellationToken token = default)
        {
            lock (_locker)
            {
                if (token.IsCancellationRequested || _WorkingStatus != ThreadStatus.None)
                {
                    return false;
                }

                DistributeCTS = CancellationTokenSource.CreateLinkedTokenSource(token);
                var workerToken = DistributeCTS.Token;
                DistributeTask = Task.Run(() => DistributeAsync(workerToken), token);
                _WorkingStatus = ThreadStatus.InProgress;
                DistributeCTS.Token.Register(() => ToReleaseSources());
            }
            return await Task.FromResult(true);
        }
		
		protected virtual void ToReleaseSources()
        {
        }

        protected static async IAsyncEnumerable<T> GetSeedsAsyncEnumer(ConcurrentQueue<T> seedModels)
        {
            while (seedModels.TryDequeue(out var result))
            {
                yield return await Task.FromResult(result);
            }
        }

        protected virtual async Task DistributeAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    if (IfSeedsCleared)
                    {
                        await _slim.WaitAsync(TimeSpan.FromMinutes(5), token);
                    }
                    else
                    {
                        token.ThrowIfCancellationRequested();

                        await Parallel.ForEachAsync(GetSeedsAsyncEnumer(Seeds),
                            new ParallelOptions { MaxDegreeOfParallelism = 4, CancellationToken = token }
                            , async (seed, pToken) =>
                            {
                                await WorkingProcessAsync(seed, pToken).ConfigureAwait(false);
                                await ValueTask.CompletedTask;
                            }).ConfigureAwait(false);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, ex.Message);
                }
            }
        }

        protected abstract Task WorkingProcessAsync(T seed, CancellationToken token);

        public virtual void Dispose()
        {
            lock (_locker)
            {
                if (_WorkingStatus == ThreadStatus.Disposed)
                {
                    return;
                }
                _WorkingStatus = ThreadStatus.Disposed;
            }
            Clear();
        }
        private void Clear()
        {
            if (DistributeCTS != null && !DistributeCTS.IsCancellationRequested)
            {
                DistributeCTS.Cancel();
            }
            /*
             * Linked CancellationTokenSource must be Dispose or it is probable to cause memory leak.
             */
            DistributeCTS?.Dispose();
        }
    }
}