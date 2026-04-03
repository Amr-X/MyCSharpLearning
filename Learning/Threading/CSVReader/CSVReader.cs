class CSVReader
{
    // Task: CVS File input, Main thread reads k chunks with each one we create a thread to process

    public string FilePath { get; set; }

    public int ChunkSize { get; set; }
    private List<string> mainData;
    private Dictionary<string, int> headerFields;
    private List<Thread> workers; // Why storing them?
    private int semaphoreMaxAllowed;
    private Semaphore semaphore; // Think of it like locking but instead of one - We can specify how many
    private readonly Lock printLocker;

    // private readonly Mutex mutex; // You can use a mutex instead of a Lock - It's semaphore but only one thread access
    // Note: It has more overhead since it can be used in an IPC (Inter Process Communication) - Can sync with other threads in different process
    // Ex. When a process writes to a file (to prevent others from doing so at the same time) and other process writes to the same file we use mutex to let one only at a time
    // Just instead of syncing on the thread level we do it on the process level

    public CSVReader(string filePath, int chunkSize)
    {
        FilePath = filePath;
        ChunkSize = chunkSize;
        mainData = [];
        headerFields = [];
        workers = [];
        semaphoreMaxAllowed = 3;
        semaphore = new(initialCount: semaphoreMaxAllowed, maximumCount: semaphoreMaxAllowed); //[-,-,-] 3 Threads allowed only at a time
        printLocker = new();
    }

    private StreamReader? ReadHeader()
    {
        if (!File.Exists(FilePath))
        {
            Console.WriteLine("No File");
            return null;
        }
        // Problems Happen Here
        StreamReader streamReader = new(FilePath);
        string? header = streamReader.ReadLine();
        if (header == null)
        {
            Console.WriteLine("No Header for CVS File");
            streamReader.Dispose();
            return null;
        }
        foreach (string fieldValue in header.Split(','))
        {
            // TryAdd? Duplicate Field? Who's Problem?
            int idx = headerFields.Count;
            headerFields.Add(fieldValue, idx);
        }
        return streamReader;
    }

    public void Read()
    {
        using StreamReader? streamReader = ReadHeader();
        if (streamReader == null)
        {
            Console.WriteLine("Some Problem");
            return;
        }
        string? line = null;

        int chunkNumber = 0;
        while ((line = streamReader.ReadLine()) != null) // Null -> EOF
        {
            //2,Appolonia,aboake1@zimbio.com,Female
            mainData.Add(line);

            if (mainData.Count >= ChunkSize)
            {
                AssignCurrentChunk(ref chunkNumber);
            }
        }

        AssignCurrentChunk(ref chunkNumber);
        lock (printLocker)
        {
            Console.WriteLine("End of file reached...");
            Console.WriteLine($"\n{Thread.CurrentThread.Name} Waiting For Workers to finish...");
        }
        workers.ForEach(worker => worker.Join());

        Console.WriteLine("All worker are done.");
    }

    private void AssignCurrentChunk(ref int chunkNumber)
    {
        if (mainData.Count == 0)
            return;

        lock (printLocker)
            Console.WriteLine(
                $"Chunk number {++chunkNumber} has been read, {mainData.Count} lines."
            );

        // Copy the chunk so each worker owns its own data snapshot.
        List<string> copyData = [.. mainData];

        Thread thread = new(() =>
        {
            // Take a slot before doing anything
            // Wait if none
            Console.WriteLine($"{Thread.CurrentThread.Name} is Waiting for Slot..");
            semaphore.WaitOne();

            Console.WriteLine($"{Thread.CurrentThread.Name} Found Slot.");
            Console.WriteLine($"{Thread.CurrentThread.Name} Will Start Now!");
            ProcessChunk(copyData); // Exception can happen here -> Use try catch finally But let's keep it simple

            // Release it once done
            semaphore.Release();
        })
        {
            Name = $"Thread {chunkNumber}",
        };

        // More and more threads are added here while some are doing nothing
        // No Reusing of threads -> Use Tasks and let the .Net runtime manage them
        workers.Add(thread);
        lock (printLocker)
            Console.WriteLine($"\t |-> A Worker ({Thread.CurrentThread.Name}) has been assigned");
        thread.Start();

        mainData.Clear();

        Thread.Sleep(1000);
    }

    private void ProcessChunk(List<string> chunk)
    {
        //2,Appolonia,aboake1@zimbio.com,Female
        //..

        GenderProcessor gr = new(chunk, headerFields);
        gr.Process();

        // Lock so nothing overlaps
        lock (printLocker)
        {
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine($"{Thread.CurrentThread.Name} is Done.");
            gr.PrintResult();
            Console.WriteLine();

            Console.ResetColor();
        }
    }
}
