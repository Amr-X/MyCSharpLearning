// Aliases
// More Importantly  -> Tuples
using PersonInfo = (string name, int age, string city);
using Graph = System.Collections.Generic.Dictionary<string, int>;
using StringList = System.Collections.Generic.List<string>;

var PrintPersonInfo = (PersonInfo p) =>
    Console.WriteLine($"Name: {p.name}, Age: {p.age}, City: {p.city}");

// Collection Expressions
// Anything that implements IList
List<int> numbers = [1, 2, 3, 4, 5];

// Not supported for Dictionary
Dictionary<string, int> productPrices = new()
{
    ["Product1"] = 1,
    ["Product2"] = 2,
    ["Product3"] = 3,
};

// Default Lambda Expression
var PrintUserName = (string userName = "Guest") => Console.WriteLine(userName);
PrintUserName();

//  Primary Constructor
class Person(string name, int age)
{
    public string Name { get; set; } = name;
    public int Age { get; set; } = age;
}
