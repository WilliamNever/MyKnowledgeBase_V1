namespace StandardLibraryForDotNetX.TasksPool.Models
{
    public class TaskDelayStartModel<T> : IDisposable
    {
        private readonly object _lock = new object();
        private CancellationTokenRegistration _stpRegistration;
        private CancellationTokenSource _childtokenSource;
        private TaskCompletionSource<TaskParameter<T>?> _taskCompletion;
        private Task _Task = Task.CompletedTask;

        public CancellationToken WorkingToken { get => _childtokenSource.Token; }
        public TaskDelayStartModel(CancellationToken ParentToken)
        {
            _childtokenSource = new CancellationTokenSource();
            _taskCompletion = new TaskCompletionSource<TaskParameter<T>?>(TaskCreationOptions.RunContinuationsAsynchronously);
            _stpRegistration = ParentToken.Register(Dispose);
        }

        public void Dispose()
        {
            _stpRegistration.Dispose();
            if (!_childtokenSource.IsCancellationRequested)
            {
                _childtokenSource.Cancel();
                _taskCompletion.TrySetResult(null);
            }
        }
        public Task Task { get { lock (_lock) { return _Task; } } }
        public void CreateWorking(Func<TaskCompletionSource<TaskParameter<T>?>, CancellationToken, Task> func)
        {
            lock (_lock) { 
                _Task = func.Invoke(_taskCompletion, _childtokenSource.Token);
            }
        }

        public bool ToProcess(TaskParameter<T> val)
        {
            return _taskCompletion.TrySetResult(val);
        }

        public bool ToProcess(T seed)
        {
            var val = new TaskParameter<T>
            {
                GetSeed = () => seed
            };
            return ToProcess(val);
        }
    }

    public class TaskParameter<T>
    {
        private Func<T>? _getSeed = null;
        public Func<T>? GetSeed { get => _getSeed; set => _getSeed = value; }
    }
}
