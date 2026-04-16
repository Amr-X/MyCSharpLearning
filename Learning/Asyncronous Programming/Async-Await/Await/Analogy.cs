static class Analogy
{
    public static void RunSync()
    {
        var start = DateTime.UtcNow;
        Log("SYNC: Starting to make some tea");
        MakeTea();
        Log($"SYNC: Tea is done. Ready to be served. Total = {ElapsedMs(start)} ms");
    }

    private static void MakeTea()
    {
        Log("SYNC: Turning kettle on");
        string water = GetWater(); // Blocking call: cannot do other work while waiting.
        PrepareCupAndIngredientsSync();
        Log($"SYNC: Pouring the {water}");
        Log("SYNC: Mixing.. And done!");
    }

    private static string GetWater()
    {
        Log("SYNC: Kettle started (4s)");
        Task.Delay(4000).Wait();
        Log("SYNC: Water is ready");
        return "Water";
    }

    private static void PrepareCupAndIngredientsSync()
    {
        Log("SYNC: Now preparing cup + ingredients (2s)");
        Task.Delay(2000).Wait();
        Log("SYNC: Cup + ingredients are ready");
    }

    // Async

    public static async Task RunAsync()
    {
        var start = DateTime.UtcNow;
        Log("ASYNC: Starting to make some tea");
        await MakeTeaAsync();
        Log($"ASYNC: Tea is done. Ready to be served. Total = {ElapsedMs(start)} ms");
    }

    private static async Task MakeTeaAsync()
    {
        Log("ASYNC: Turning kettle on");
        Task<string> waterTask = GetWaterAsync();

        // This work is done while the kettle is heating.
        await PrepareCupAndIngredientsAsync();

        string water = await waterTask;
        Log($"ASYNC: Pouring the {water}");
        Log("ASYNC: Mixing.. And done!");
    }

    private static async Task<string> GetWaterAsync()
    {
        Log("ASYNC: Kettle started (4s)");
        await Task.Delay(4000);
        Log("ASYNC: Water is ready");
        return "Water";
    }

    private static async Task PrepareCupAndIngredientsAsync()
    {
        Log("ASYNC: Preparing cup + ingredients while waiting (2s)");
        await Task.Delay(2000);
        Log("ASYNC: Cup + ingredients are ready");
    }

    private static void Log(string message)
    {
        Console.WriteLine(
            $"[{DateTime.Now:HH:mm:ss.fff}] [T{Environment.CurrentManagedThreadId}] {message}"
        );
    }

    private static long ElapsedMs(DateTime startUtc)
    {
        return (long)(DateTime.UtcNow - startUtc).TotalMilliseconds;
    }
}
