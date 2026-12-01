using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace StandardLibraryForDotNetX.TasksPool.Models
{
    public abstract class PooledTaskModel<T> : IDisposable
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

        public PooledTaskModel(ILogger<PooledTaskModel<T>> logger)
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

        public async Task<bool> Start(CancellationToken token = default)
        {
            lock (_locker)
            {
                if (_WorkingStatus != ThreadStatus.None)
                {
                    return false;
                }
                _WorkingStatus = ThreadStatus.InProgress;
            }

            DistributeCTS = new CancellationTokenSource();
            DistributeTask = Task.Run(() => DistributeAsync(DistributeCTS.Token), token);
            _stpRegistration = token.Register(() => Stop());
            return await Task.FromResult(true);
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

                    if (Seeds.TryDequeue(out var seed))
                    {
                        await WorkingProcessAsync(seed, token).ConfigureAwait(false);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, ex.Message);
                }
            }
            lock (_locker)
            {
                _WorkingStatus = ThreadStatus.None;
            }
        }
        public void Stop()
        {
            lock (_locker)
            {
                if (_WorkingStatus == ThreadStatus.Disposed || _WorkingStatus == ThreadStatus.None)
                {
                    return;
                }
                _WorkingStatus = ThreadStatus.Disposed;
            }
            Clear();
        }

        protected abstract Task WorkingProcessAsync(T seed, CancellationToken token);

        public void Dispose()
        {
            Clear();
        }
        private void Clear()
        {
            DistributeCTS?.Cancel();
            _stpRegistration.Dispose();
        }
    }

    [Flags]
    public enum ThreadStatus
    {
        None = 0,
        InProgress = 1,
        Disposed = 2,
    }
}