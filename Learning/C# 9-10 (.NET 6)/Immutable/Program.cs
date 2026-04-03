using static System.Console;

Person p = new() // To Use Object Initializer - You need a way to use set but only one time at initialization time - Yeah that is where the name "Init" Came from
{
    Name = "Amr",
    Age = 30,
    BirthDate = DateTime.Now,
};
ImmutableStruct immutableStruct = new() { Value = 10 };

// Immutable Person
// Avoid Accidental Changes -> Using Api's or normal code
// Thread Safe -> Values don't change - No Locks Required
class Person
{
    // Name, Age, BirthDate  - All Immutable
    private readonly string _name;
    private readonly int _age;
    private readonly DateTime _birthDate;

    // No Setters
    public string Name
    {
        get => _name;
        init
        {
            // Logic here?
            _name = value;
        }
    }
    public int Age
    {
        get => _age;
        init => _age = value;
    }
    public DateTime BirthDate
    {
        get => _birthDate;
        init => _birthDate = value;
    }

    // Combined
    public string OtherImmutableName { get; init; }

    public Person(string name, int age, DateTime birthDate = default)
    {
        _name = name;
        _age = age;
        _birthDate = birthDate;
    }

    public Person() { }
}
