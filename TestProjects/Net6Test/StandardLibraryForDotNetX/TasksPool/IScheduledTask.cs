namespace StandardLibraryForDotNetX.TasksPool
{
    public interface IScheduledTask
    {
        string TaskName { get; }
        /// <summary>
        /// to define whether the task can be enable
        /// </summary>
        bool IsEnabled { get; }
        Task<bool> SetupAsync(CancellationToken stoppingToken);
        Task ExecuteAsync(CancellationToken stoppingToken);
    }
}
