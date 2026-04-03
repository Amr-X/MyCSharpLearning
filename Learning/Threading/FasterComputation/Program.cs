var arr = new int[100];
for (int i = 0; i < arr.Length; i++)
    arr[i] = i;

// 4 Operations
// Max,Min,Sum,Find 44;

// Do it one at a time? Slow
// Let's Use Threads to achieve this
int max = 0;
int min = 0;
int sum = 0;
bool found44 = false;

Thread maxThread = new(() => max = arr.Max());
Thread minThread = new(() => min = arr.Min());
Thread sumThread = new(() => sum = arr.Sum());
Thread found44Thread = new(() => found44 = arr.Contains(44));

// All go at same time
maxThread.Start();
minThread.Start();
sumThread.Start();
found44Thread.Start();
// Here is Task which I don't know yet
Task<bool> found22Task = Task.Run(() => arr.Contains(100));

// What is this? Assume its' not there
// We (Main Thread) will continue to execute after starting the threads immediately
// So, We will print the above default values because no thread has finishied it's job
// To fix this, Sit and wait for them to be done
maxThread.Join();
minThread.Join();
sumThread.Join();
found44Thread.Join();
// No Wait for task?


Console.WriteLine(
    $"""
Max: {max}
Min: {min}
Sum: {sum}
Found 44: {found44}
Found 22: {found22Task.Result} 
""" // .Result Waits and blocks the main thread until the task is done
);
