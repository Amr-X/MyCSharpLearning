class CallBackExample
{
    // Callback is a method to run after the execution of a thread
    // Correction -> Method you pass to other method to call later (Or doesn't)
    public static void Run()
    {
        // Simple task
        // Download a file from the internet

        // We have ParameterizedThreadStart Delegate that accepts object type - You can use it but this way is better
        // To wrap you method in a anonymous method
        Thread DownloadFileThread = new(() => DownloadFile(FinishedDownloadingCallback));
        // Start Downloading
        DownloadFileThread.Start();

        DoSomeWork();
        // Done work

        // Let's wait for the file to finish - Or Don't
        DownloadFileThread.Join();

        // We don't now have to say Hey, FileDownloadingThread I will do this after waiting for you
        // But It's Hey, You do this after you are done - Whether I wait or not
        Console.WriteLine("Main Thread has finished.");
    }

    private static void DownloadFile(Action callback)
    {
        Console.WriteLine("Downloading file now");

        Thread.Sleep(10000);
        string fileContent = "Some file content";

        Console.WriteLine("Printing file content");
        Console.WriteLine($"FileContent: {fileContent}");
        callback();
    }

    private static void FinishedDownloadingCallback()
    {
        Console.WriteLine(
            $"Thread {Thread.CurrentThread.ManagedThreadId} has finished downloading"
        );
    }

    private static void DoSomeWork()
    {
        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine("Main Thread Working..");
            Thread.Sleep(1000);
        }
    }
}
