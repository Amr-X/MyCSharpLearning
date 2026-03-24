using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace StringDateTimeMath
{
    internal class Program
    {
        static void String()
        {
            string x = "Hello"; // Immutable on heap
            // How? CLR has Intern pool memory that checks if "Hello" Already Exist or not -> Memory Optimization
            string p = "Hello"; // p = x => "Hello"
            string xp = string.Intern("what"); // Enforce it by this
            Console.WriteLine($"Is x and p same: {x == p} Both Point at \"{p}\"\n");

            // Look at the different Constructor here
            string stringFromConstructor = new string(x.ToCharArray());

            // ToUpper - ToLower - Trim - StartWith - EndWith - Replace - Remove - Contains

            // Split
            string toSplit = "Hello,There,What,Come,Here";
            var words = toSplit.Split(',');
            Console.WriteLine($"Splitting \"{toSplit}\" by , - Here are the words" );
            foreach (var word in words)
            {
                Console.WriteLine(word);
            }
            Console.WriteLine();
            // Substring
            Console.WriteLine("Splitting from 6 position to 5");
            var subString = toSplit.Substring(6,5);
            Console.WriteLine("Result: " + subString); // There
            Console.WriteLine();

            // Static 
            // Copy - IsNullOrWhiteSpace - IsNullOrEmpty - 

            // Join - Concat - Format
            var combined = string.Join(",", words);
            Console.Write("Joining Words back by ',':");
            Console.WriteLine(combined);
            Console.WriteLine();

            // Concat
            var concat = string.Concat(words);
            Console.Write("Concat Using String.Concat (Equivalent to '+'): ");
            Console.WriteLine(concat);
            Console.WriteLine();

            // Format 
            Console.WriteLine("Formating the Old Way");
            var formated = string.Format("value: {0},value: {1},value: {2}", 10, combined, new {Id = 100,Name = "Amr",Age = 20});
            Console.WriteLine(formated);
            Console.WriteLine();

            Console.ReadKey();
            Console.Clear();

        }
        static void StringBuilder()
        {

            // Normal Languages String -> You can mutate 

            StringBuilder sb = new StringBuilder("SomeStringHere");
            sb.Append(" OtherString");
            for (int i = 0; i < sb.Length; i++)
            {
                sb[i] = 'i'; // Provides set indexer
            }

            // No Need For Demonstration
            Console.WriteLine(sb.ToString());
            Console.WriteLine(sb);

            Console.ReadKey();
            Console.Clear();
        }
        static void DateTimeM()
        {
            DateTime dt = new DateTime(2026, 6, 3, 13, 38, 10);
            DateTime dt2 = DateTime.UtcNow;
            DateTime dt3 = DateTime.Now;

            // Has to be in some default format
            DateTime dt5 = DateTime.Parse("2 16 2008 12:15:12 PM");
            DateTime dt6 = DateTime.Parse("2-16-2008");

            // My Own Format
            DateTime dt7 = DateTime.ParseExact("1323,3,30", "yyyy,M,d", CultureInfo.InvariantCulture);

            Console.WriteLine("Custom Parsed Date (ParseExact):");
            Console.WriteLine(dt7);
            Console.WriteLine();

            // Specify Your Own Format - Use '' to escape it
            string x = dt5.ToString("'Day:' dddd, 'Month:' MMMM, 'Year:' yyyy");
            Console.WriteLine("Custom Formatted Date:");
            Console.WriteLine(x);
            Console.WriteLine();

            Console.WriteLine("Long Time String of dt5:");
            Console.WriteLine(dt5.ToLongTimeString());
            Console.WriteLine();

            Console.WriteLine("Date created using constructor (dt):");
            Console.WriteLine(dt);
            Console.WriteLine();

            Console.WriteLine("Current UTC Time (dt2):");
            Console.WriteLine(dt2);
            Console.WriteLine();

            Console.WriteLine("Current Local Time (dt3):");
            Console.WriteLine(dt3);
            Console.WriteLine();

            Console.WriteLine("Parsed Date with Time (dt5):");
            Console.WriteLine(dt5);
            Console.WriteLine();

            Console.WriteLine("Parsed Date without Time (dt6):");
            Console.WriteLine(dt6);


            // Time Span => Time Between
            DateTime date = Convert.ToDateTime("3 1 2025"); 
            DateTime now = new DateTime(2026,3,6);
            TimeSpan span = now - date; // 1Year, 5 days -> 370 days in total
        }

        static void MathM()
        {
            double a = 5.1;
            double b = 4.6;

            Console.WriteLine("Math.Abs(-10): " + Math.Abs(-10));
            Console.WriteLine("Math.Ceiling(a): " + Math.Ceiling(a));
            Console.WriteLine("Math.Floor(a): " + Math.Floor(a));
            Console.WriteLine("Math.Round(a): " + Math.Round(a));

            Console.WriteLine("Math.Max(a, b): " + Math.Max(a, b));
            Console.WriteLine("Math.Min(a, b): " + Math.Min(a, b));

            Console.WriteLine("Math.Pow(2, 3): " + Math.Pow(2, 3));
            Console.WriteLine("Math.Sqrt(16): " + Math.Sqrt(16));

            Console.ReadKey();
            Console.Clear();

        }

        static void Regex()
        {

            Regex reg = new Regex(@"^(\+2)?0(1[0125])\d{8}$");

            while (true)
            {
                Console.WriteLine("Enter An Egyptian Phone Number: ");
                string input = Console.ReadLine().Trim();
                if(reg.Match(input).Groups[2].Value == "10")
                {
                    Console.WriteLine("You are a Vodafone User");
                }
                if (reg.IsMatch(input))
                {
                    Console.WriteLine("valid");
                }
                else Console.WriteLine("Invalid",10,1,1,1,1,1,1,1,1,1,1,1);

                Console.ReadKey();
                Console.Clear();
            }
        }

        static void Main(string[] args)
        {
            String();
            StringBuilder();
            DateTimeM();
            MathM();
            Regex();

        }
        
    }



}
