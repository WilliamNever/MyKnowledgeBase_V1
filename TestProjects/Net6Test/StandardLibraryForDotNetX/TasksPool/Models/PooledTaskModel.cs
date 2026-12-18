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
        private readonly SemaphoreSlim _slim = new SemaphoreSlim(0, 1);

        private readonly static ConcurrentQueue<T> Seeds = new ConcurrentQueue<T>();
        public static bool IfSeedsCleared { get => Seeds.IsEmpty; }
        private Task? DistributeTask;
        private CancellationTokenSource? DistributeCTS;
        public Task? WorkingTask { get { lock (_locker) { return DistributeTask; } } }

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

        public async Task<bool> SetupAsync(CancellationToken token = default)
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
                return true;
            }
        }

        protected virtual void ToReleaseSources()
        {
        }

        private async Task DistributeAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    if (IfSeedsCleared)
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

    public enum ThreadStatus
    {
        None = 0,
        InProgress = 1,
        Disposed = 2,
    }
}