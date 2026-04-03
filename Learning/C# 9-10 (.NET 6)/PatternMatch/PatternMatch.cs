namespace PatternMatch;

public static class PatternMatchExamples
{
    // Before Pattern Matching
    public static string GetAllObjectTypeInfo(Object obj)
    {
        // Works For now with int,string,Person
        if (typeof(string) == obj.GetType())
        {
            string s = (string)obj;
            return $"""
                Type: string
                Value: {s}
                Length: {s.Length}
                """;
        }
        else if (typeof(int) == obj.GetType())
        {
            int i = (int)obj; // Unboxing
            return $"""
                Type: int
                Value: {i}
                is Even: {i % 2 == 0}
                """;
        }
        else if (typeof(Person) == obj.GetType())
        {
            Person p = (Person)obj;
            return $"""
                Type: Person
                Name: {p.Name}
                Age: {p.Age}
                """;
        }
        else
        {
            return "Some Object Type";
        }
    }

    public static string GetAllObjectTypeInfoPatternMatching(object obj)
    {
        if (obj is string s)
        {
            return $"""
                Type: string
                Value: {s}
                Length: {s.Length}
                """;
        }
        else if (obj is int i)
        {
            return $"""
                Type: int
                Value: {i}
                is Even: {i % 2 == 0}
                """;
        }
        else if (obj is Person p)
        {
            return $"""
                Type: Person
                Name: {p.Name}
                Age: {p.Age}
                """;
        }
        else
            return "Some Object Type";
    }

    public static string ObjectInfoSwitch(object obj)
    {
        switch (obj)
        {
            case string s:
                return $"""
                    Type: string
                    Value: {s}
                    Length: {s.Length}
                    """;
            case int i:
                return $"""
                    Type: int
                    Value: {i}
                    is Even: {i % 2 == 0}
                    """;
            case Person p:
                return $"""
                    Type: Person
                    Name: {p.Name}
                    Age: {p.Age}
                    """;
            default:
                return "Some Object Type";
        }
    }

    public static string ObjectInfoSwitchExpression(object obj)
    {
        return obj switch
        {
            string s => $"""
                Type: string
                Value: {s}
                Length: {s.Length}
                """,
            int i => $"""
                Type: int
                Value: {i}
                is Even: {i % 2 == 0}
                """,
            Person p => $"""
                Type: Person
                Name: {p.Name}
                Age: {p.Age}
                """,
            _ => "Some Object Type",
        };
    }

    // When pattern
    public static string ObjectInfoSwitchExpressionWhen(object obj)
    {
        return obj switch
        {
            string s when s.Length > 5 => $"""
                Type: string
                Value: {s}
                Length: {s.Length}
                """,
            int i when i > 10 => $"""
                Type: int
                Value: {i}
                is Even: {i % 2 == 0}
                """,
            Person p when p.Age > 18 => $"""
                Type: Person
                Name: {p.Name}
                Age: {p.Age}
                """,
            _ => "Some Object Type",
        };
    }

    // Logical-Relational Pattern
    public static string IntegerInfo(int i)
    {
        if (i is > 0 and < 10)
            return "Single Digit Positive Integer";
        if (i is not 0)
            return "It's not Zero";
        return i switch
        {
            > 0 => "Positive Integer",
            < 0 => "Negative Integer",
            _ => "Zero",
        };
    }

    // Property Pattern
    public static string PersonInfo(Person p)
    {
        return p switch
        {
            { Name: "Amr", Age: 21 } => "It's Amr!",
            { Name: "Amr" } => "It's Amr but I don't know his age!",
            { Age: 21 } => "It's someone who is 21 years old but I don't know his name!",
            { Age: < 18 } => "It's someone who is under 18 years old but I don't know his name!",
            _ => "No idea who this is!",
        };
        // Can do this
        return p switch
        {
            Person { Name: "Amr", Age: 21 } a => $"It's {a.Age}",
            //..
        };
        // Same as
        return p switch
        {
            Person a when a.Name == "Amr" && a.Age == 21 => $"It's {a.Age}",
            //..
        };
    }

    // Tuple Pattern
    public static string PersonInfoTuple(Person p)
    {
        return (p.Name, p.Age) switch
        {
            ("Amr", 21) => "It's Amr!",
            ("Amr", _) => "It's Amr but I don't know his age!",
            (_, 21) => "It's someone who is 21 years old but I don't know his name!",
            (_, < 18) => "It's someone who is under 18 years old but I don't know his name!",
            _ => "No idea who this is!",
        };
    }

    // Positional Pattern
    public static string PersonInfoPositional(Person p)
    {
        // return (p.Name, p.Age) switch
        return p switch // Decontruct p to (name,age) tuple
        {
            ("Amr", 21) => "It's Amr!",
            ("Amr", _) => "It's Amr but I don't know his age!",
            (_, 21) => "It's someone who is 21 years old but I don't know his name!",
            (_, < 18) => "It's someone who is under 18 years old but I don't know his name!",
            _ => "No idea who this is!",
        };
    }
}

public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    // Positional Pattern
    public void Deconstruct(out string name, out int age) => (name, age) = (Name, Age);
}
