static class ProblemWithThreads
{
    // "Waiting threads are wasteful."
    // async/await exists exactly to avoid wasting threads on I/O waits.
    // Quick rule:

    // I/O-bound work (DB, HTTP, file): prefer async/await.
    // CPU-bound work (heavy calculations): use threads/Task.Run/parallelism.

    // AI Comment
    public static void Run()
    {
        // Main thread starts 2 long-running tasks. Both are waiting for I/O Operation ( Opening a file, Connecting to a database, Network request, etc.)
        new Thread(IOTask).Start();
        new Thread(IOTask).Start();

        // Great, Now you have 2 threads doing nothing useful, The bigger the App the greater the problem
        // Solution is to make the thread go do some useful work and when I/O is done we assign any other thread available
        // Don't forget the creating and destroying process is costly using raw threads
        Console.WriteLine("Main thread continues it's execution doing some work");
        MainWork();
        Console.WriteLine("Main Thread terminate here.. Waiting for any foreground process");
    }

    private static void IOTask()
    {
        Console.WriteLine("Starting IO Operation");
        // This is not Simulating Work, It's a Simulating Waiting
        Thread.Sleep(new Random().Next(5, 10 + 1) * 1000); // Simulation Delay -> But it's not doing some actual work on CPU, It's waiting for some data to arrive
        Console.WriteLine("Finished IO Operation");
    }

    private static void MainWork()
    {
        Console.WriteLine("Main thread is doing some work");
        Thread.Sleep(2000);
        Console.WriteLine("Main thread finished its work");
    }
}
