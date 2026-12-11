namespace StandardLibraryForDotNetX.TasksPool.Models
{
    public class TaskDelayStartModel<TIn> : IDisposable
    {
        private readonly object _lock = new object();
        private CancellationTokenSource _childtokenSource;
        private TaskCompletionSource<TaskParameter<TIn>?> _taskCompletion;
        private List<Task> _Tasks = new List<Task>();

        public CancellationToken WorkingToken { get => _childtokenSource.Token; }
        public TaskDelayStartModel(CancellationToken ParentToken)
        {
            _childtokenSource = CancellationTokenSource.CreateLinkedTokenSource(ParentToken);
            _taskCompletion = new TaskCompletionSource<TaskParameter<TIn>?>(TaskCreationOptions.RunContinuationsAsynchronously);
        }

        public void Dispose()
        {
            if (!_childtokenSource.IsCancellationRequested)
            {
                _childtokenSource.Cancel();
                _taskCompletion.TrySetResult(null);
            }
            _childtokenSource.Dispose();
        }
        public List<Task> Tasks { get { lock (_lock) { return _Tasks; } } }
        public void CreateWorking(Func<TaskCompletionSource<TaskParameter<TIn>?>, CancellationToken, Task> func)
        {
            lock (_lock) {
                /*
                 * With the following clause to block the task to wait the result value.
                 * var rsl = await _taskCompletion.Task.ConfigureAwait(false);
                 */
                _Tasks.Add(func.Invoke(_taskCompletion, _childtokenSource.Token));
            }
        }

        public bool ToProcess(TaskParameter<TIn> val)
        {
            return _taskCompletion.TrySetResult(val);
        }

        public bool ToProcess(TIn seed)
        {
            var val = new TaskParameter<TIn>
            {
                GetSeed = () => seed
            };
            return ToProcess(val);
        }
        public Task ToResultAsync()
        {
            return Task.WhenAll(Tasks);
        }
    }

    public class TaskDelayStartModelWithOutput<TIn, TOut> : IDisposable
    {
        private readonly object _lock = new object();
        private CancellationTokenSource _childtokenSource;
        private TaskCompletionSource<TaskParameter<TIn>?> _taskCompletion;
        private List<Task<TOut>> _Tasks = new List<Task<TOut>>();

        public CancellationToken WorkingToken { get => _childtokenSource.Token; }
        public TaskDelayStartModelWithOutput(CancellationToken ParentToken)
        {
            _childtokenSource = CancellationTokenSource.CreateLinkedTokenSource(ParentToken);
            _taskCompletion = new TaskCompletionSource<TaskParameter<TIn>?>(TaskCreationOptions.RunContinuationsAsynchronously);
        }

        public void Dispose()
        {
            if (!_childtokenSource.IsCancellationRequested)
            {
                _childtokenSource.Cancel();
                _taskCompletion.TrySetResult(null);
            }
            _childtokenSource.Dispose();
        }
        public List<Task<TOut>> Tasks { get { lock (_lock) { return _Tasks; } } }
        public void CreateWorking(Func<TaskCompletionSource<TaskParameter<TIn>?>, CancellationToken, Task<TOut>> func)
        {
            lock (_lock) {
                /*
                 * With the following clause to block the task to wait the result value.
                 * var rsl = await _taskCompletion.Task.ConfigureAwait(false);
                 */
                _Tasks.Add(func.Invoke(_taskCompletion, _childtokenSource.Token));
            }
        }

        public bool ToProcess(TaskParameter<TIn> val)
        {
            return _taskCompletion.TrySetResult(val);
        }

        public bool ToProcess(TIn seed)
        {
            var val = new TaskParameter<TIn>
            {
                GetSeed = () => seed
            };
            return ToProcess(val);
        }
        public Task<TOut[]> ToResultAsync()
        {
            return Task.WhenAll(Tasks);
        }
    }

    public class TaskParameter<T>
    {
        private Func<T>? _getSeed = null;
        public Func<T>? GetSeed { get => _getSeed; set => _getSeed = value; }
    }
}
