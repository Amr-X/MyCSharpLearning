using System.Reflection.Metadata.Ecma335;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using static System.Console;

// Ignore Address Property here
Person p1 = new("Name", 33, new("city1", "street1"));
p1.Address.ZipCode = "3434"; // Change -> Setter
Person p2 = p1;
ClassPerson p1c = new("Name", 33);
ClassPerson p2c = p1c;

WriteLine("For Two Classes");
WriteLine("p1c. Name: " + p1c.Name + " Age: " + p1c.Age);
WriteLine("p2c = p1c");
WriteLine("Are Same Object? " + (p1c == p2c));
WriteLine(
    "Are Equal by value? You have to implement IEquatable: "
        + (p1c.Name == p2c.Name && p1c.Age == p2c.Age)
);

WriteLine("For Two Records");
WriteLine("p1. Name: " + p1.Name + " Age: " + p1.Age);
WriteLine("p2 = p1");
WriteLine("Are Same Object? using object.ReferenceEquals: " + (object.ReferenceEquals(p1, p2)));
WriteLine("Are Equal by value? Using (p1 == p2) " + (p1 == p2));

//////////////////////////////////////////////////////////////////////////////////////
// Copying and dealing with "with" Expression
// Simple task: We want to copy p1c to p3
ClassPerson p3 = p1c; // That is reference copy, Both points to same object

// Okay, Let's just create a new one and copy the values
ClassPerson p4 = new(p1c.Name, p1c.Age, p1c.Address); // Right, But do we have to do that every time?

// Simple, Let's make it inside the object itself and call it "Clone"
ClassPerson p5 = p1c.Clone();

// Change if you want
// p5.Name = "New Name"; // We Can't change

// Now, Forget all this mess
// Records has build in "with" expression, A Clone Method and Value based Equality
Person p6 = p1; // Again, Reference Copy
Person p7 = p1 with { }; // But this is like Clone, Shallow Copy

// Even better, is that we can't change the properties of record, Remember?
// But with "with" we can
Person p8 = p1 with
{
    Name = "New Name",
}; // Change after cloning only

//////////////////////////////////////////////////////////////////////////////////////

// Decontructing Records
(string name, int age, Address address) = p1; // By default

// Recursive?
(string Name, int Age, (string City, string Street)) = p1; // Very cool
var (name1, age1, address1) = p1;

// ToString Method
// TypeName {PropertyName1 = Value1,PropertyName2 = {InnerPropertyName1 = Value1,..},..}
WriteLine("ToString Person: " + p1);

//////////////////////////////////////////////////////////////////////////////////////

List<int> values = [23, 4, 5, 2123, 5];

// Index
Index i = ^1;
int value1 = values[i];

// Range
Range r = 1..2;
List<int> rangeValues1to2 = values[r]; // Calls Slice

Func<int, int, string> AddFunc =
    static /*If you want to not see the outside */
    string /*C# 10 Return Type of Anonymous Functions Optional*/
    (x, y) => $"{x}+ {y} = {x + y}";
