using StandardLibraryForDotNetX.TasksPool.Models;

namespace StandardLibraryForDotNetX.TasksPool
{
    public interface ITaskStepJob<T> where T : WorkingDomainModel
    {
        ITaskStepJob<T>? NextStepJob { get; set; }
        ITaskStepJob<T> SetNext(ITaskStepJob<T> nextStepJob);
        void ToWork();
        void AddNewSeed(T seed);
        Task<List<T>> RegisterPreHandlingSeeds(IEnumerable<T>? preWorkingResults = null);
        void AddNewSeeds(IEnumerable<T> seeds);

    }
}
