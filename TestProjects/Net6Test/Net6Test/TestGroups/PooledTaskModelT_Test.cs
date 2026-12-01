using Microsoft.Extensions.Logging;
using StandardLibraryForDotNetX.TasksPool.Models;

namespace Net6Test.TestGroups
{
    public class PooledTaskModelT_Test
    {
        public static async Task Test_v1()
        {
            List<PledWrokTsk> workers = new List<PledWrokTsk>();
            for (int i = 0; i < 5; i++)
            {
                workers.Add(new PledWrokTsk(new ILogger()));
            }

            var cs = new CancellationTokenSource();
            foreach (var worker in workers) {
                var rsl = await worker.Start(cs.Token);
            }
            for (int i = 0; i < 10; i++)
            {
                PledWrokTsk.AddSeeds(new List<string> { i.ToString() });
            }
            foreach (var worker in workers) {
                worker.ToWork();
            }
            await Task.Delay(10 * 1000);
            Console.WriteLine($"Again start");
            for (int i = 0; i < 10; i++)
            {
                PledWrokTsk.AddSeeds(new List<string> { $"I - {i.ToString()}" });
            }
            foreach (var worker in workers)
            {
                worker.ToWork();
            }
            await Task.Delay(15 * 1000);
            foreach (var worker in workers)
            {
                worker.Stop();
            }
            await Task.Delay(10 * 1000);
            cs.Cancel();
        }
    }

    public class PledWrokTsk : PooledTaskModel<string>
    {
        public PledWrokTsk(ILogger<PledWrokTsk> logger) : base(logger)
        {
        }

        protected override async Task WorkingProcessAsync(string seed, CancellationToken token)
        {
            Console.WriteLine($"Enter #{Id}");
            await Task.Delay(3 * 1000, token);
            Console.WriteLine($"Seed - {seed}");
            Console.WriteLine($"Exit #{Id}");
        }
    }
    public class ILogger : ILogger<PledWrokTsk>
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull
        {
            return null;
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return true;
        }

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
        }
    }
}
