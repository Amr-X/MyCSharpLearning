//Why this?
class ClassPerson
{
    public string Name { get; init; }
    public int Age { get; init; }
    public Address? Address { get; init; }

    public ClassPerson(string name, int age, Address? address = null)
    {
        Name = name;
        Age = age;
        Address = address;
    }

    public ClassPerson Clone()
    {
        // Shallow Copy => Copies the value of the fields, Classes are like Pointers, So it's same object
        return new ClassPerson(Name, Age, Address); // Address is reference to the Address object, so it this Address will be the same object for the copied object

        // Deep Copy => Copies the value of the fields, if reference we do it recursively
        return new ClassPerson(Name, Age, new Address(Address.City, Address.Street)); // Explicit
        return new ClassPerson(Name, Age, Address with { }); // Better
        // return new ClassPerson(Name,Age,Address.Clone()); //
    }
}

// When you can do this

// 1. Don't Change by default
// 2. They can change explicitly
// 3. Value based Equality - Compiler generate == and Equals
// 4. Deconstructs - Compiler generate Deconstruct Method
// 5. Better ToString method

// Class can't inherit from record and record can't inherit from class, But both can inherit from record class
public record Person(string Name, int Age, Address Address);

public record class Address(string City, string Street)
{
    public string ZipCode { get; set; } // It's mutable
}

// You can do record struct
public record struct Point(int X, int Y); // Value type that has Equals(Already there) and ToString(Not That good) and Deconstructing(Nice to have) and Working with "with"(Great to have)

public readonly record struct ReadOnlyPoint(int X, int Y); // + Immutable
