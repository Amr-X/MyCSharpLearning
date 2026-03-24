using System;
using System.Net;

namespace ExceptionHandling;

public static class CheckedExamples
{
    public static void Checked()
    {
        try
        {
            Console.WriteLine("Enter a value to be added to int.MaxValue: ");
            int x = int.Parse(Console.ReadLine().Trim()); // Null Ref here -> 1 // Format Invalid -> 2
            checked
            {
                int y = int.MaxValue + x; // Overflow -> 3
            }
        }
        catch (OverflowException ex)
        {
            Console.WriteLine(ex.Message);
            Console.WriteLine(ex.StackTrace);
            Console.WriteLine("Like what did you expect?");
        }
        catch (NullReferenceException ex)
        {
            Console.WriteLine(ex.Message);
            Console.WriteLine(
                "Don't know how Console.ReadLine returns null - I Just Empty string always!"
            );
        }
        catch (FormatException ex)
        {
            Console.WriteLine(ex.Message);
            Console.WriteLine("That wasn't a number buddy!");
        }
    }
}
