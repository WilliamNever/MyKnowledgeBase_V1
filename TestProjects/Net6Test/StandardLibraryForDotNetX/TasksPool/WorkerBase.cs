using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StandardLibraryForDotNetX.ScheduledTaskServiceTemplate.Interfaces;

namespace StandardLibraryForDotNetX.TasksPool
{
    /// <summary>
    /// Here is the Main IHostedService to define how to invoke the tasks in template.
    /// </summary>
    public abstract class WorkerBase<T> : BackgroundService
    {
        /// <summary>
        /// the interval to filter out available task/s
        /// </summary>
        public const int _interval = 1 * 60 * 1000;

        protected readonly ILogger<T> _logger;
        protected IServicesFactory _serviceFactory;
        protected List<IScheduledTask>? _scheduledTasks;
        public WorkerBase(ILogger<T> logger, IServicesFactory ServiceFactory)
        {
            _logger = logger;
            _serviceFactory = ServiceFactory;
        }
        public override async Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation($"{nameof(StartAsync)} - {DateTimeOffset.Now}");
            /*
             * cannot use -
             *      using var scope = _serviceFactory.RefreshProviderScope();
             * when scope is disposed, it will dispose all the services that comes from the scope.
             */
            var scope = _serviceFactory.RefreshProviderScope();
            var provider = scope.ServiceProvider;
            _scheduledTasks = _serviceFactory.GetRequiredServices<IScheduledTask>(provider).Where(x => x.IsEnabled).ToList();
            await base.StartAsync(cancellationToken);
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
            if (_scheduledTasks != null)
            {
                var setupTasks = new List<IScheduledTask>();
                foreach (var task in _scheduledTasks)
                {
                    if (await task.SetupAsync(stoppingToken))
                    {
                        setupTasks.Add(task);
                    }
                    else
                    {
                        _logger.LogCritical($"Failed to setup Task {task.TaskName}.");
                    }
                }

                while (!stoppingToken.IsCancellationRequested)
                {
                    foreach (var task in setupTasks)
                    {
                        _ = task.ExecuteAsync(stoppingToken);
                    }

                    try
                    {
                        await Task.Delay(_interval, stoppingToken);
                    }
                    catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                    {
                        _logger.LogInformation($"Exited by manully stop.");
                        break;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Unknown Error raised.");
                    }
                }
            }
            await Task.CompletedTask;
        }
        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation($"Start - {nameof(StopAsync)} - {DateTimeOffset.Now}");
            await base.StopAsync(cancellationToken);
            _scheduledTasks?.Clear();
            _logger.LogInformation($"Exit - {nameof(StopAsync)} - {DateTimeOffset.Now}");
        }
    }
}
