using Microsoft.Extensions.Logging;

namespace StandardLibraryForDotNetX.TasksPool.Models
{
    public abstract class PooledTaskModel_StepJob_SeparateChildrenTasks<T, TP>
        : PooledTaskModel_SeparateChildrenTasks<T, TP> where TP : PooledTaskModel_StepJob_SeparateChildrenTasks<T, TP>
        , ITaskStepJob<T> where T : WorkingDomainModel
    {
        public PooledTaskModel_StepJob_SeparateChildrenTasks(ILogger<TP> logger) : base(logger)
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

        public void SetNext(ITaskStepJob<T> nextStepJob)
        {
            throw new NotImplementedException();
        }
    }
}
