using Microsoft.Extensions.Logging;
using StandardLibraryForDotNetX.TasksPool.Models;
using System.Collections.Concurrent;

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
            foreach (var worker in workers)
            {
                var rsl = await worker.SetupAsync(cs.Token);
            }
            for (int i = 0; i < 10; i++)
            {
                PledWrokTsk.AddSeeds(new List<string> { i.ToString() });
            }
            foreach (var worker in workers)
            {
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

        public static async Task YieldCollection_Test()
        {
            for (int i = 0; i < 10; i++)
            {
                Seeds.Enqueue($"A - {i}");
            }

            //await foreach (var sd in GetCQ(Seeds, 3))
            //{
            //    Console.WriteLine($"Result - {sd}");
            //}
            //await Task.Delay(10 * 1000);

            var tsk1 = Parallel.ForEachAsync(GetCQ(Seeds), new ParallelOptions { MaxDegreeOfParallelism = 1 }, async (ts, token) =>
            {
                Console.WriteLine($"CQ 1 - {ts}");
                await ValueTask.CompletedTask;
            });
            var tsk2 = Parallel.ForEachAsync(GetCQ(Seeds), new ParallelOptions { MaxDegreeOfParallelism = 2 }, async (ts, token) =>
            {
                Console.WriteLine($"CQ 2 - {ts}");
                await ValueTask.CompletedTask;
            });

            await Task.WhenAll(tsk1, tsk2);
        }

        private static ConcurrentQueue<string> Seeds = new ConcurrentQueue<string>();

        private static async IAsyncEnumerable<string> GetCQ(ConcurrentQueue<string> strings)
        {
            while (strings.TryDequeue(out var result))
            {
                yield return await Task.FromResult(result);
            }
        }

        public static async Task Test_v2()
        {
            var cs = new CancellationTokenSource();
            var worker = new PledWrokTsk(new ILogger());
            var rsl = await worker.SetupAsync(cs.Token);

            for (int i = 0; i < 10; i++)
            {
                PledWrokTsk.AddSeeds(new List<string> { i.ToString() });
            }
            worker.ToWork();
            
            await Task.Delay(6 * 1000);
            await Task.Delay(10 * 1000);
            cs.Cancel();
            worker.Stop();
        }
    }

    public class PledWrokTsk : PooledTaskModel_SeparateChildrenTasks<string>
    {
        public PledWrokTsk(ILogger<PledWrokTsk> logger) : base(logger)
        {
        }

        protected override async Task WorkingProcessAsync(string seed, CancellationToken token)
        {
            Console.WriteLine($"Enter #{Id}");
            await Task.Delay(10 * 1000, token);
            token.ThrowIfCancellationRequested();
            Console.WriteLine($"Seed - {seed} - {DateTime.Now}");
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
