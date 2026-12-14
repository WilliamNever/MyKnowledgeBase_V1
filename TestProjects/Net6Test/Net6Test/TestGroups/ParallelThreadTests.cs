namespace Net6Test.TestGroups
{
    public class ParallelThreadTests
    {
        public static object _locker = new object();
        public static async Task ForeachAsyncTest_V1()
        {
            var list = new List<int>();
            Parallel.For(0, 1000, (int i) => {
                lock (_locker)
                {
                    list.Add(i);
                }
            });

            var tokenSource = new CancellationTokenSource();
            var tsk = Parallel.ForEachAsync(list,
                new ParallelOptions { MaxDegreeOfParallelism = 4, CancellationToken = tokenSource.Token },
                async (itm, cnlt) => {
                    try
                    {
                        await Task.Delay(2_000, cnlt);
                        Console.WriteLine(itm);
                    }
                    catch (Exception ex)
                    {
                    }
                });

            await Task.Delay(3_000);
            tokenSource.Cancel();

            try
            {
                await tsk;
            }
            catch (Exception ex)
            {
            }
            await Task.Delay(15_000);
        }
    }
}
