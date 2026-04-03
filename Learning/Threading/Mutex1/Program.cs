// This Program writes to the console synchronously with other processes using a Mutex
using System;

int processId = Environment.ProcessId;
TimeSpan timeSpan = new(0, 0, 3);
using Mutex mutex = new(false, "ConsoleWriteMutex");
while (true)
{
    // Wait for mutex
    mutex.WaitOne();
    // Print for 5s
    TimeOnly start = TimeOnly.FromDateTime(DateTime.Now);
    while (TimeOnly.FromDateTime(DateTime.Now) - start < timeSpan)
    {
        Console.WriteLine($"Hello From Process {processId}");
        Thread.Sleep(300);
    }
    Console.WriteLine($"{processId} took {timeSpan.Seconds}\n");

    mutex.ReleaseMutex(); // No need for try finally
}
