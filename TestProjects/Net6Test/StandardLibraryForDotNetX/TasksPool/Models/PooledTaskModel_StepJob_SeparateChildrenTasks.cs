using Microsoft.Extensions.Logging;

namespace StandardLibraryForDotNetX.TasksPool.Models
{
    public abstract class PooledTaskModel_StepJob_SeparateChildrenTasks<T>
        : PooledTaskModel_SeparateChildrenTasks<T, PooledTaskModel_StepJob_SeparateChildrenTasks<T>> //where TP : PooledTaskModel_SeparateChildrenTasks<T, TP>
        , ITaskStepJob<T> where T : WorkingDomainModel
    {
        protected int _RefererenceCount = 0;
        protected int HotWorkingNum = 32;
        public PooledTaskModel_StepJob_SeparateChildrenTasks(
            ILogger<PooledTaskModel_StepJob_SeparateChildrenTasks<T>> logger) : base(logger)
        {
        }

        public ITaskStepJob<T>? NextStepJob { get; set; }

        public void AddNewSeed(T seed)
        {
            AddSeed(seed);
            var rsl = Interlocked.Increment(ref _RefererenceCount);
            if (rsl > HotWorkingNum)
            {
                ToWork();
            }
        }

        public void AddNewSeeds(IEnumerable<T> seeds)
        {
            AddSeeds(seeds);
            var rsl = Interlocked.Add(ref _RefererenceCount, seeds.Count());
            if (rsl > HotWorkingNum)
            {
                ToWork();
            }
        }

        public override void ToWork()
        {
            try
            {
                if (_slim.CurrentCount < 1)
                {
                    _slim.Release();
                }

                var rsl = Interlocked.Exchange(ref _RefererenceCount, 0);

                _logger.LogInformation($"_RefererenceCount = {rsl} in {GetType().Name} {DateTime.Now.ToString()} To start working for Seeds.Count = {Seeds.Count}");

            }
            catch (Exception ex)
            {
                var err = $"Try to release SemaphoreSlim over the max count 1 - {_id} - {DateTime.UtcNow}" +
                    $" - {ex.Message}";
                _logger.LogError(ex, err);
            }
        }

        public Task<List<T>> RegisterPreHandlingSeeds(IEnumerable<T>? preWorkingResults = null)
        {
            throw new NotImplementedException();
        }

        protected override Task WorkingProcessAsync(T seed, CancellationToken token)
        {
            throw new NotImplementedException();
        }

        public ITaskStepJob<T> SetNext(ITaskStepJob<T> nextStepJob)
        {
            NextStepJob = nextStepJob;
            return NextStepJob;
        }

        protected override async Task DistributeAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    if (IfSeedsCleared)
                    {
                        NextStepJob?.ToWork();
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
    }
}
