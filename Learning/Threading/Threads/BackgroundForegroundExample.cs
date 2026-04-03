using System.Threading;

class BackgroundForegroundExample
{
    public static void Run()
    {
        // This exhibits foreground vs background thread behavior
        BackgroundTest shortTest = new BackgroundTest(10);
        Thread foregroundThread = new Thread(new ThreadStart(shortTest.RunLoop));
        foregroundThread.Name = "FT";

        BackgroundTest longTest = new BackgroundTest(50);
        Thread backgroundThread = new Thread(new ThreadStart(longTest.RunLoop));
        backgroundThread.Name = "BT";
        backgroundThread.IsBackground = true;

        foregroundThread.Start();
        backgroundThread.Start();

        // Main Thread is done - But it waits for the foreground thread to finish
        // Also: There is more than 3 threads within this App -> GC, Finalizer, Debugger and more
    }
}

class BackgroundTest
{
    private readonly int maxIterations;

    public BackgroundTest(int maxIterations)
    {
        this.maxIterations = maxIterations;
    }

    public void RunLoop()
    {
        for (int i = 0; i < maxIterations; i++)
        {
            Console.WriteLine(
                "{0} count: {1}",
                Thread.CurrentThread.IsBackground ? "Background Thread" : "Foreground Thread",
                i
            );
            Thread.Sleep(250);
        }

        Console.WriteLine(
            "{0} finished counting.",
            Thread.CurrentThread.IsBackground ? "Background Thread" : "Foreground Thread"
        );
    }
}
