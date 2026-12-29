using Microsoft.Extensions.Logging;

namespace StandardLibraryForDotNetX.TasksPool.Models
{
    public abstract class PooledTaskModel_StepJob_SeparateChildrenTasks<T>
        : PooledTaskModel_SeparateChildrenTasks<T, PooledTaskModel_StepJob_SeparateChildrenTasks<T>> //where TP : PooledTaskModel_SeparateChildrenTasks<T, TP>
        , ITaskStepJob<T> where T : WorkingDomainModel
    {
        public PooledTaskModel_StepJob_SeparateChildrenTasks(
            ILogger<PooledTaskModel_StepJob_SeparateChildrenTasks<T>> logger) : base(logger)
        {
        }

        public ITaskStepJob<T>? NextStepJob { get; set; }

        public void AddNewSeed(T seed)
        {
            throw new NotImplementedException();
        }

        public void AddNewSeeds(IEnumerable<T> seeds)
        {
            throw new NotImplementedException();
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
    }
}
