// Problems: 1. Data Inconsistency <- This Example
//           2. Race Condition <- Depends on who reaches the data first or when will stopped accessing it
//           3. Deadlock <- With Locking, Thread 1 Blocks data A Thread 2 Blocks data B - Thread 1 need B so it waits meanwhile Thread 2 need A so it waits
//                  Who Should free A? Thread 1 but thread can't continue it need data B And so on
//           4. Starvation <- Once the lock is free, any waiting thread could just use the data but low priority threads will wait in the queue for sometime
class SharedResourceExample
{
    public static int i = 0;

    // What is happening?
    // One word: Atomicity, i++ isn't one instruction it's 1.Read i 2.Add 1  3.Write value to i
    // One thread do something amidst of this we switch to other thread
    // Also, Why doesn't happen at short time code? To show this you need the Os to switch to other thread - More time than the time slice
    public static void Run()
    {
        // Let's have two threads
        // 1 -> i++ 1M times
        // 2 -> i++ 1M times

        // i++
        int j = i;
        Thread t1 = new(() =>
        {
            for (int j = 0; j < 1000_000; j++)
                i++;
        });
        Thread t2 = new(() =>
        {
            for (int j = 0; j < 1000_000; j++)
                i++;
        });
        t1.Start();
        t2.Start();

        t1.Join();
        t1.Join();

        // What is the value of i? 2M?
        Console.WriteLine(i); // I got 1600896
    }
}

class DeadlockExample
{
    static object locker1 = new object();

    static object locker2 = new object();

    static void Run()
    {
        new Thread(() =>
        {
            lock (locker1) // at 2sec - Locked
            {
                Thread.Sleep(1000); // 3 sec -> go the main
                lock (locker2) // 5 sec - Can't access - Blocked/ 7 -> go to main - Same..
                    ; // Deadlock
            }
        }).Start();
        lock (locker2) // 1 sec - Locked
        {
            Thread.Sleep(1000); // 2 sec -> go to Thread
            lock (locker1) // 4 sec - Can't access - Blocked /  6 -> go to Thread - Same..
                ; // Deadlock
        }
    }
}
