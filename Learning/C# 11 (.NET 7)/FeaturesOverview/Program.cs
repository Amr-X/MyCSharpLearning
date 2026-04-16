using System.Diagnostics.CodeAnalysis;

static void RawString()
{
    int number = 330;
    // $$$ -> {{{}}}
    // Delimiter can be more """"...
    //
    string jsonData = $$$"""
        T <- First Character printed on screen no space before it, It's aligned with the ""
        {
            "Name": "Amr",
            "Age": 30,
            "Number": {{{number}}}
        }
        """;
    Console.WriteLine(jsonData);
}
static void ListPattern()
{
    /*
    1- First numbers is 10
    2- Second number less than 25
    3- Third number is 50 or 100
    4- Fourth is anything
    5- has only 4 numbers
    */
    int[] number = [10, 20, 50, 5555]; // <- True
    // Ugly looking code
    bool isMatch =
        number.Length == 4
        && number[0] == 10
        && number[1] < 25
        && (number[3] == 50 || number[3] == 100);
    // Better
    isMatch = number is [10, < 25, 50 or 100, _];
    Console.WriteLine(isMatch);
}
static void SlicePattern()
{
    // number is [10, < 25, 50 or 100, ..]; This means it have more than 4 numbers
    int[] number = [10, 20, 50, 5555, 1000]; // <- True
    bool isMatch = number is [10, < 25, 50 or 100, ..];
    Console.WriteLine(isMatch);
}
static void VarPattern()
{
    // Capture
    int[] numbers = [10, 30, 50, 11, 354, 123];
    if (numbers is [var first, .. var middle, var last])
    {
        Console.WriteLine($"First: {first}, Middle: {string.Join(",", middle)}, Last: {last}");
    }
}

Person p = new(); // Error unless [SetsRequiredMembers] is used on the constructor
Person p1 = new() { Name = "Name", Age = 30 };

// Ref Struct
int x = 10;
double z = 20.5;
RefStruct refStruct = new(ref x, ref z);
x = 55;
z = 34.3;
Console.WriteLine(refStruct.refInt + " " + refStruct.refDouble);

class Person
{
    public required string Name { get; set; }
    public required int Age { get; set; }

    [SetsRequiredMembers]
    public Person()
    {
        Name = string.Empty;
        Age = 0;
    }
}

// Can only have ref fields, Pointers
// a lot of refs here
ref struct RefStruct
{
    public ref int refInt;
    public ref double refDouble;

    public RefStruct(ref int x, ref double z)
    {
        // Don't forget this assignment
        refInt = ref x;
        refDouble = ref z;
    }
}
