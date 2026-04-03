using System.Data;
using static System.Console;

// No Data Shared Across Threads -> Thread Safe Code

Random random = new();

WriteLine("MainThread Starts..");

Thread numbersThread = new(() =>
{
    WriteLine($"{Thread.CurrentThread.Name} Thread Started..");
    for (int i = 1; i <= 10; i++)
    {
        WriteLine($"{Thread.CurrentThread.Name}: {i}");
        Thread.Sleep(1000);
    }
    WriteLine($"{Thread.CurrentThread.Name} Thread Finished.");
})
{
    Name = "Number",
};

Thread alphabetThread = new(() =>
{
    WriteLine($"{Thread.CurrentThread.Name} Thread Started..");
    for (char i = 'A'; i <= 'Z'; i++)
    {
        WriteLine($"{Thread.CurrentThread.Name}: {i}");
        Thread.Sleep(500);
    }
    WriteLine($"{Thread.CurrentThread.Name} Thread Finished.");
})
{
    Name = "Alphabet",
};

Thread randomNumberThread = new(() =>
{
    WriteLine($"{Thread.CurrentThread.Name} Thread Started..");
    DateTime finishTime = DateTime.Now.AddSeconds(5);
    while (DateTime.Now < finishTime)
    {
        int number = random.Next(101);
        WriteLine($"{Thread.CurrentThread.Name}: {number}");
        Thread.Sleep(100);
    }
    WriteLine($"{Thread.CurrentThread.Name} Thread Finished.");
})
{
    Name = "Random Number",
};

numbersThread.Start();
alphabetThread.Start();
randomNumberThread.Start();

numbersThread.Join();
alphabetThread.Join();
randomNumberThread.Join();

WriteLine("All threads have completed Their tasks. Exiting...");
