using System.Globalization;

class GenderProcessor
{
    public List<string> Data { private get; init; }

    private Dictionary<string, int> Genders { get; set; }

    // Should be static - This is a mess i will just leave it as it is
    private int GenderIdx { get; init; }

    public GenderProcessor(List<string> data, Dictionary<string, int> headerFields)
    {
        Data = data;
        Genders = new() { ["male"] = 0, ["female"] = 0 };
        GenderIdx = headerFields["gender"]; // "gender" - What? why not "gndr" or "Gender"?
    }

    public void Process()
    {
        foreach (string line in Data)
        {
            string[] values = [.. line.Split(',')]; // [2,..,..,Female]
            if (values.Length <= GenderIdx)
                continue;
            string gender = values[GenderIdx].Trim().ToLower(); // Female
            if (Genders.ContainsKey(gender))
                Genders[gender]++;
        }
        // Just to simulate delay -> After processing we stop for random time
        Random random = new();
        Thread.Sleep(random.Next(2, 6) * 1000);
    }

    public void PrintResult()
    {
        foreach (var (gender, count) in Genders)
            Console.WriteLine($"{gender.Capitalize()}: {count}"); // Male: 100
    }
}

// Shouldn't be here - But i don't care
static class StringExtensions
{
    public static string Capitalize(this string str)
    {
        TextInfo ti = CultureInfo.CurrentCulture.TextInfo;
        return ti.ToTitleCase(str);
    }
}
