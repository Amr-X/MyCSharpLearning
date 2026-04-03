// Top Level Statements has to be on top of the file
//using C__9_10__.NET_6_; // Only here
global using C__9_10__.NET_6_; // Any Where in the project
global using PatternMatch;
using static PatternMatch.PatternMatchExamples;

Console.WriteLine("Hello, World!");
Sample.SampleMethod();
string info = PersonInfo(new Person { Name = "Amr", Age = 21 });

// Compiler creates Program class - Can't Make Program class

static void NullableRef()
{
    string? input = Console.ReadLine(); // returns string?
    Console.WriteLine(input!.Length); // Remove warning
    if (input != null)
        Console.WriteLine(input.Length); // Null? Do nothing
    Console.WriteLine(input?.Length); // Null? Calls CW(null);
}
static string GetStringDefault() => new("default");
