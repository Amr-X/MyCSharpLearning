using System.Collections.Concurrent;

namespace ConcurrentCollectionExamples;

class Examples
{
    public static void Run()
    {
        // No Need For locking and monitoring explicitly
        // This code is not perfect
        ConcurrentQueue<int> queue = new();
        bool thread1Done = false;
        bool thread2Done = false;
        new Thread(() =>
        {
            for (int i = 0; i < 1000; i++)
            {
                queue.Enqueue(i);
                Thread.Sleep(100);
            }
            thread1Done = true;
        }).Start();
        new Thread(() =>
        {
            for (int i = 0; i < 1000; i++)
            {
                queue.Enqueue(i);
                Thread.Sleep(100);
            }
            thread2Done = true;
        }).Start();

        new Thread(() =>
        {
            while (!thread1Done || !thread2Done)
            {
                while (queue.Count > 0)
                {
                    if (!queue.TryDequeue(out int value))
                        continue;
                    Console.WriteLine(value);
                }
            }
        }).Start();
    }
}
