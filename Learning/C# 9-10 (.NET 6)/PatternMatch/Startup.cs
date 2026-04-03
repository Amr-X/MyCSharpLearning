using System;
using System.Runtime.CompilerServices;

namespace C__9_10__.NET_6_;

public class Startup
{
    [ModuleInitializer] // Tells compiler to run before Main method
    public static void MainInitializer()
    {
        Console.WriteLine("Running Setup");
        Initialize1();
        Initialize2();
    }

    private static void Initialize1()
    {
        Console.WriteLine("One");
    }

    private static void Initialize2()
    {
        Console.WriteLine("Two");
    }
}
