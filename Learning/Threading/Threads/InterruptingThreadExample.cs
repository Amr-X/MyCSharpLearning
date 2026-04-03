using System.Threading;

class InterruptingThreadExample
{
    public static void Run()
    {
        Thread thread = new(new InterruptingThreadWorker().Run);
        thread.Start();

        Thread.Sleep(3000);
        thread.Interrupt();
    }
}

class InterruptingThreadWorker
{
    public void Run()
    {
        try
        {
            Console.WriteLine("Thread Started: Doing work for 10 seconds...");
            Thread.Sleep(10000); // Going to interrupt here
            Console.WriteLine("Thread Done.");
        }
        catch (ThreadInterruptedException)
        {
            Console.WriteLine("Thread isn't finished yet, It has been interrupted!");
        }
    }
}
