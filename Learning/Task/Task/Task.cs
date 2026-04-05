using Microsoft.VisualBasic;

namespace TPL;

// Abstraction: Abstract the low-level details (Thread Pool, Task Scheduler)
// Efficiency: It uses the thread pool to maximize resource utilization
// Cancelation: A way to cancel a thread on certain condition
// Task Continuation: What to do after a particular task done it's job (Finished, Failed, Canceled)
// Parallelism: Do a task in parallel on more than one CPU core (Ex. Searching using Parallel.ForEach or something)
//              -> This need a lot of work to be done by the programmer, Managing the threads manually and Making sure they don't overlap and coordinate with each other, and how to stop the other threads if does the job (Found the Key)? The Linear Search
// Using Async/Await: No thead is blocked waiting for IO operation

// Crucial Note: Tasks runs on a background thread, So if main is done, All Tasks terminate whether finished or not
public class TaskExamples
{
    public static void Run()
    {
        // Create a task
        Task task1 = new(() =>
        {
            Console.WriteLine("Task1 is running...");
            Thread.Sleep(5000);
            Console.WriteLine("Task1 completed.");
        });
        task1.Start(); // Manually
        Task task2 = Task.Run(() =>
        {
            Console.WriteLine("Task2 is running...");
            Task sleepyTask = Task.Run(() =>
            {
                Thread.Sleep(7000);
            });
            sleepyTask.Wait();
            Console.WriteLine("Task2 completed.");
        });
        Task task3 = Task.Factory.StartNew(() =>
        {
            Console.WriteLine("Task3 is running...");
            // Using Task.Delay - Simpler way
            Task.Delay(2000).Wait(); // Creates a task that runs for 2 seconds, So you have to wait for it
            Console.WriteLine("Task3 completed.");
        });
        Task<bool> task4 = Task.Factory.StartNew(() =>
        {
            Console.WriteLine("Task4 is running...");
            Task.Delay(10_000).Wait();
            Console.WriteLine("Task4 completed.");
            return true;
        });

        // task1.Wait(); // Join
        // task2.Wait(); // Join
        // task3.Wait(); // Join
        // task4.Wait(); // Join
        // One line
        int completedTask = Task.WaitAny(task1, task2, task3, task4); // Returns index of which one is done first
        Console.WriteLine($"Task {completedTask} Completed first"); // Task 3

        // task4.Result; if called without waiting, it blocks the current thread until the task is done

        Console.WriteLine("Waiting for all threads completion");
        Task.WaitAll(task1, task2, task3, task4);
        Console.WriteLine($"Task 4 returns {task4.Result}");
        Console.WriteLine($"Main thread is done.");
    }

    public static void RunContinuation()
    {
        // 5s to finish
        Task<int> task1 = Task.Run(() =>
        {
            Console.WriteLine("Staring Task1");
            int sum = GetSum(100);
            Console.WriteLine("Task1 Completed");
            return sum;
        });
        // Here is a task to do after task1 is done
        // Continuation task
        Task task1Continuation = task1.ContinueWith(
            ( /*This is task 1*/
                PreviousTask
            ) =>
            {
                // What if we can't? Look at TaskStatus Enum
                if (PreviousTask.Status == TaskStatus.Faulted)
                {
                    Console.WriteLine(
                        $"An Exception(s) has occurred. First Exception Message: {PreviousTask.Exception!.InnerExceptions[0].Message}"
                    );
                    return;
                }
                if (PreviousTask.IsCompleted) // Just to be sure
                {
                    // Just Prints the value
                    Console.WriteLine($"Task1 Result is {PreviousTask.Result}");
                }
            }
        );
        //Task.WaitAll(task1Continuation);
        Console.ReadKey(); // Now this blocks the main thread until key is pressed <- It's a blocking call
        Console.WriteLine("Main Thread is done..");
    }

    public static void RunCancellation()
    {
        using CancellationTokenSource cts = new();
        CancellationToken getSumCancellationToken = cts.Token;
        Task Continuation = Task.Run(
                () =>
                {
                    Console.WriteLine("Staring Task1");
                    int sum = GetSumCancelable(100, getSumCancellationToken);
                    return sum;
                },
                getSumCancellationToken // Why? Tells the TaskSchedular that this task could be canceled before it even starts
            )
            .ContinueWith(
                (PreviousTask) =>
                {
                    if (PreviousTask.IsCanceled)
                    {
                        Console.WriteLine("Task1 Got Canceled");
                    }
                    else if (PreviousTask.IsCompletedSuccessfully) // IsCompleted means it's done it's job whether successfully or with exception
                    {
                        Console.WriteLine("Task1 Has Been Completed!");
                    }
                    Console.WriteLine($"Sum is at {PreviousTask.Result}");
                }
            );
        Console.WriteLine("Task GetSum has been assigned.");
        Console.ReadKey();
        cts.Cancel();
        Console.ReadKey();
        Console.WriteLine("Program terminates..");
    }

    // When I tell you to wait for 1H, You can sit there staring at wall doing nothing like an idiot (Wait) (WaitAll) (WaitAny)
    // Or, You can do any thing useful withing that hour (Await) (WhenAll) (WhenAny)
    public static async Task RunAwaitVsWaitAsync() // Ignore async and Task return type for now
    {
        Console.WriteLine($"Start delay at {DateTime.Now:HH:mm:ss}");

        Task.Delay(2000).Wait(); // The threads running this waits here doing nothing

        Console.WriteLine($"End delay at {DateTime.Now:HH:mm:ss}");

        //
        Thread.Sleep(2000);

        //
        Console.WriteLine($"Start delay at {DateTime.Now:HH:mm:ss}");

        await Task.Delay(2000); // The thread running this is not blocked, It or other some thread can do other work while waiting for the delay to finish, So it's more efficient

        Console.WriteLine($"End delay at {DateTime.Now:HH:mm:ss}");
    }

    public static async Task AsyncMethods()
    {
        string fileName = "File.txt";
        using FileStream fileStream = new(fileName, FileMode.OpenOrCreate, FileAccess.ReadWrite);

        using (StreamWriter writer = new(fileStream, leaveOpen: true))
        {
            string content = "";
            for (int i = 0; i < 10; i++)
                content += $"Line {i}\n";
            Task writerTask = writer.WriteAsync(content);
            // writerTask.Wait(); // Wait for it to finish before reading
            // Or don't and do something else while it's done <- The thread that will run this method
            await writerTask; // better
        }
        fileStream.Seek(0, SeekOrigin.Begin);
        using (StreamReader reader = new(fileStream, leaveOpen: true))
        {
            Task<string> readerTask = reader.ReadToEndAsync();
            string content = await readerTask; // Await asynchronously instead of blocking with Result
            // Same as above can use await // Better
            Console.WriteLine($"File Content: {content}");
        }
    }

    public static int GetSum(int n)
    {
        int sum = Enumerable.Range(1, n).Sum();
        Task.Delay(5000).Wait();
        // Maybe Exception?
        if (new Random().Next(0, 2) == 1) // 0 or 1 50% chance to throw and exception
            throw new Exception("You got unlucky"); // Important Note: Task running this will be in Faulted state and doesn't make the application crash
        // Unless you call .Result or .Wait() or await, Then the exception will be rethrown on the calling thread
        return sum;
    }

    private static int GetSumCancelable(int n, CancellationToken token)
    {
        int sum = 0;
        for (int i = 1; i <= n; i++)
        {
            // Or token.ThrowIfCancellationRequested(); // To throw an exception that can be catched in the continuation task
            if (token.IsCancellationRequested)
            {
                Console.WriteLine("GetSum Method Got Canceled - Current sum will return to caller");
                return sum;
            }
            sum += i;
            Task.Delay(1000, token).Wait(token); // To be cancelable on the waiting time as well
            Console.Clear();
            Console.WriteLine($"Current Sum at {sum}");
            Console.WriteLine("Press any key to cancel at any time");
        }
        return sum;
    }
}
