// Ignore Spelling: LINQ

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ
{
    internal class Employee
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string City { get; set; }

        public IEnumerable<string> ToEnumerable()
        {
            yield return ID.ToString();
            yield return Name;
            yield return Age.ToString();
            yield return City;
        }
    }
    internal class Person
    {
        public string Name { get; set; }

        public Person(string name)
        {
            Name = name;
        }
        public override string ToString() => $"This Person Name: {Name}.";
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            // Some Data -> Could be in collections - DB Rows - Json files - Xml files
            var data = new List<Employee>
            {
                new Employee { ID = 1, Name = "John Doe", Age = 30, City = "New York" },
                new Employee { ID = 2, Name = "Jane Smith", Age = 25, City = "Los Angeles" },
                new Employee { ID = 3, Name = "Michael Brown", Age = 40, City = "Chicago" },
                new Employee { ID = 4, Name = "Emily Davis", Age = 30, City = "Los Angeles" },
                new Employee { ID = 5, Name = "David Wilson", Age = 28, City = "Seattle" }
            };

            // LINQ (Language Integrated Query) -SQL-Like Syntax

            var LAPeople = data.Where((Employee e) => e.City == "Los Angeles"); // Add more if you want - Works in Enumerable
            // Empty Enumerable If Empty

            // Deferred Execution
            // Doesn't run until we use foreach or GetEnumerator() method

            // If List<System.Object>
            var t = data.OfType<string>();

            // Any Default returns default value if not found - Instaed of Exception
            var firstLA = data.FirstOrDefault((e) => e.City == "Los Angeles");
            var lastLA = data.LastOrDefault(e => e.City == "Los Angeles");

            var employee30YearsOrderedByName = data.Where(e => e.Age == 30).OrderBy(e => e.Name);
            var first = employee30YearsOrderedByName.ElementAtOrDefault(0); // Like Index
            // Yes, If it's a DLL It's O(N) Operation
            Console.WriteLine(first?.Name);

            data.SingleOrDefault(e => e.Age == 25); // Good
            data.SingleOrDefault(e => e.Age == 100); // Null - Default
            try
            {
                data.SingleOrDefault(e => e.Age == 30); // Multiple 30's - Exception
            }
            catch (Exception ex) {
                Console.WriteLine(ex.Message);
            }


            // Select = Transform
            var peopleNames = data.Select(e => new Person(e.Name));
            foreach(var name in peopleNames) Console.WriteLine(name);

            // Don't understand fully
            var p = data.SelectMany(e => e.ToEnumerable()); // e => [id,name,age,city]

            // Skip, SkipWhile(condition)

            // Basic stuff -> Sum,Max,Avg,Count - Quantifiers

        }
    }
}
