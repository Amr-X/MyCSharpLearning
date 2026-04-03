using System.Diagnostics.Tracing;
using System.IO.Pipelines;
using System.Runtime.CompilerServices;

namespace Examples;

class Monitor
{
    static int sharedData = 0;

    // Locker has to be a ref type -> Runtime stores lock state on the object (HeaderData)
    // Very Important: Header Data: 1 Word SyncBlock (Lock state here) - 1 Word RTTI (Runtime type info)
    static object locker = new(); // Just anything they can agree to use

    public static void Run()
    {
        Thread t1 = new(Inc),
            t2 = new(Inc);

        t1.Start();
        t2.Start();
        t1.Join();
        t2.Join();
        Console.WriteLine(sharedData);
    }

    static void Inc()
    {
        for (int i = 0; i < 1000_000; i++)
        {
            System.Threading.Monitor.Enter(locker);
            try
            {
                // Called the critical code
                sharedData++;
            }
            catch (Exception)
            {
                Console.WriteLine(
                    "Exception happened while a thread was here,We have to free the lock in finally block"
                );
            }
            finally
            {
                System.Threading.Monitor.Exit(locker);
                // You can reroll here if you did something that didn't finish here
                // A bank operation that transfer's money to you and exception happens while doing so
                // BankMoney = OldBankMoney or something
            }
        }
    }
}

// Syntax Sugar
class Lock
{
    static int sharedData = 0;
    static object locker = new();

    public static void Run()
    {
        Thread t1 = new(Inc),
            t2 = new(Inc);

        t1.Start();
        t2.Start();
        t1.Join();
        t2.Join();
        Console.WriteLine(sharedData);
    }

    static void Inc()
    {
        for (int i = 0; i < 1000_000; i++)
        {
            // Any other thread waits in a queue -> FIFO when they continue
            lock (locker)
            {
                sharedData++;
            } // If exception happens this calls Monitor.Exit(locker)
            // Safe release
        }
    }
}

class EventExample
{
    // Task: One Thread reads from a data that other slow thread should generate at
    // Problems? Yes, How to tell Thread 1 Wait until thread 2 is done? Doing a loop?
    // Here is analogy: Man 1 can't do job until man 2 is done
    // What Man1 Does: 1). He checks on him every single second. Too much? Every hour - Maybe he misses? Bad
    // 2) A Manager (Os) that tells man 1 when man 2 will finish his work <- Good
    // This just answers my question of why not simple boolean value
    // We use events which are direct way of telling the os hey this thread is waiting because of this even didn't occur

    static int size = 20;
    static int batchSize = 3;
    static int[] data = new int[size];

    // static bool dataArrived = false;

    static ManualResetEvent dataArrived = new(false);

    public static void Run()
    {
        new Thread(() =>
        {
            // 1 -> 20
            for (int i = 0; i < data.Length; i++)
            {
                data[i] = i + 1;
                Thread.Sleep(100);
            }
            // dataArrived = true;
            dataArrived.Set();
        }).Start();
        new Thread(() =>
        {
            // Print the values

            // Look at the analogy you get why this sucks
            // while (!dataArrived)
            //     Thread.Sleep(1000);
            dataArrived.WaitOne();

            for (int i = 0; i < data.Length; i++)
            {
                Console.WriteLine($"{i}: {data[i]}");
            }
        }).Start();
    }

    public static void RunBatches()
    {
        new Thread(() =>
        {
            // 1 -> 20
            for (int i = 0; i < data.Length; )
            {
                int j = batchSize;
                while (j-- > 0 && i < data.Length)
                {
                    data[i] = i + 1;
                    Thread.Sleep(200);
                    i++;
                }
                Console.WriteLine("A Batch is Done");
                dataArrived.Set();
                // When to Rest? Here?
                // Shouldn't we give the waiting threads time?
                // And do they run immediately or they become in a runnable state and run later?
                // I don't get how we are saying batch done and then in an instant no it's not done
                dataArrived.Reset();
            }
        }).Start();
        new Thread(() =>
        {
            // Print the values

            // Look at the analogy you get why this sucks
            // while (!dataArrived)
            //     Thread.Sleep(1000);

            int i = 0;

            while (i < data.Length)
            {
                dataArrived.WaitOne();

                Console.WriteLine("Printing a Batch");
                int j = batchSize;
                while (j-- > 0 && i < data.Length)
                {
                    var now = TimeOnly.FromDateTime(DateTime.Now);
                    Console.WriteLine($"Time is {now.Minute}:{now.Second}:{now.Millisecond}");
                    Console.WriteLine($"{i}: {data[i]}");
                    i++;
                }
            }
        }).Start();
    }
}

class WaitPulse
{
    // Task: A queue buffer which one generate data and other use
    // Problems:
    static Queue<int> buffer = new(10);
    static bool done = false;
    static object queueLocker = new();

    public static void Run()
    {
        Thread producer = new(() =>
        {
            for (int i = 0; i < 10_000; )
            {
                lock (queueLocker)
                {
                    while (buffer.Count >= buffer.Capacity)
                    {
                        Console.WriteLine("Full Buffer - Waiting");
                        System.Threading.Monitor.Wait(queueLocker);
                    }

                    buffer.Enqueue(i++);
                    System.Threading.Monitor.Pulse(queueLocker);
                }

                Thread.Sleep(700); // Slow production
            }

            lock (queueLocker)
            {
                done = true;
                System.Threading.Monitor.PulseAll(queueLocker);
            }
        });

        Thread consumer = new(() =>
        {
            int batch = 1;

            while (true)
            {
                lock (queueLocker)
                {
                    while (buffer.Count == 0 && !done)
                    {
                        System.Threading.Monitor.Wait(queueLocker);
                    }

                    if (buffer.Count == 0 && done)
                        break;

                    Console.WriteLine($"Batch number {batch++}");
                    while (buffer.Count > 0)
                    {
                        Thread.Sleep(100);
                        Console.WriteLine(buffer.Dequeue());
                    }

                    System.Threading.Monitor.Pulse(queueLocker);
                }
            }
        });

        consumer.Start();
        producer.Start();
        consumer.Join();
        producer.Join();
    }
}
