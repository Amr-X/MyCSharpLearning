using System.Threading;

class ThreadCreationExample
{
    public int MaxThreadCount { get; init; }

    // That is dangerous, Cpu 100% But Notice Os will not create that much at some point
    public void RunInfiniteWork()
    {
        for (int i = 0; i < MaxThreadCount; i++)
        {
            // i -> Id;
            Console.WriteLine($"Creating thread {i}:");
            new Thread(new ThreadStart(DoInfiniteWork)).Start();
        }
    }

    // This is Okay, Creating threads is a lightweight operation, but os doesn't even consider running them
    public void RunSleeping()
    {
        for (int i = 0; i < MaxThreadCount; i++)
        {
            // i -> Id;
            Console.WriteLine($"Creating threadSleeping {i}:");
            new Thread(new ThreadStart(DoSleeping)).Start();
        }
    }

    private static void DoInfiniteWork()
    {
        while (true)
        {
            ;
        }
    }

    private static void DoSleeping()
    {
        while (true)
        {
            Thread.Sleep(1000);
        }
    }
}
