class Program
{
    static void Main()
    {
        // The .Net Thread Pool (Thread Recycling) is a collection of threads managed by the .Net runtime.
        // Since creating and destroying threads is kind of an expensive operation
        // For example Removing the stack that was allocated for the thread and reallocating for other one
        // Why not reuse that tread for other coming work?

        // So, Task is simply a an abstraction over the Thread Pool
        // Creating a Task doesn't mean a new thread for it, But the Thread Pool will decide that for us

        // NonGeneric Task Takes Action Type No Return Type
        Task task1 = new(() =>
        {
            Console.WriteLine("Task 1 Running");
            Thread.Sleep(1000);
            Console.WriteLine("Task 1 Completed after 1 Second");
        });
        // Also, You can access thread pool directly - Low level API
        ManualResetEvent mre = new(false);
        //Note: It's a assigned to a background thread if main thread is done, then it stops
        ThreadPool.QueueUserWorkItem(state => // State is unused here, You can pass any data
        {
            Console.WriteLine("Task 2 Running");
            Thread.Sleep(1500);
            Console.WriteLine("Task 2 Completed after 1.5 Second");
            // Done Tell main thread to stop waiting
            mre.Set();
        });
        // How to wait?
        mre.WaitOne(); // Waits for the signal to be set by task2
        // Yeah, It's not pretty bad, Use Task

        // Starting the task means queuing it - Not running it immediately.
        task1.Start(); // => Start
        task1.Wait(); // ==> Join

        // Generic Task - To Pass data to a thread
        string message = "This is a Message";
        Task<string> task2 = new(() => PrintAndWaitAndReturn(message));
        task2.Start();
        task2.Wait();
        Console.WriteLine($"Returned Result from task2: {task2.Result}"); // Notice: Main will be here accessing something that will given after 2 seconds
        // But it will return the value correct => How? Because it's like join - It will wait for the task to complete
    }

    // I don't know man, It's an Example. A shit one but it works
    static string PrintAndWaitAndReturn(string message)
    {
        Console.WriteLine("Task 2 Running");
        Console.WriteLine($"Printing message: {message}");
        Thread.Sleep(2000);
        Console.WriteLine($"Task 2 Completed after 2 Seconds with Message: {message}");
        return message;
    }
}
