using CollectionExample;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Security.Permissions;

namespace Collection
{
    internal class Program
    {
        static void List()
        {
            // Nothing here just normal c++ vector
            List<int> l = new List<int>() { 1,3,4,5,6,10};
            var a = l.ToArray();
            List <int> newL = new List<int>(l); // Constructors take a collection
            Console.WriteLine(l.Count);
            l.Clear();
            Console.WriteLine(l.Count);

            Console.WriteLine();
        }
        static void Dictionary()
        {
            // Can't Use Key as Null -> How to hash a null ref?
            Dictionary<string, int> myDict = new Dictionary<string, int>()
            {
                {"aa",3 },
                {"bb",5 }
            };
            myDict.Add("a", 1);
            myDict.Add("b", 2);
            myDict.Add("c", 3);
            myDict.Add("d", 4);

            Dictionary<string,int>.KeyCollection keys = myDict.Keys;
            var values = myDict.Values;

            // Duplicate - Throws Exception
            //            myDict.Add("a", 3);

            if (!myDict.ContainsKey("a"))
            {
                myDict["a"] = 5;

            }
            var a = myDict.ToArray();
            foreach(var b in a)
            {
                Console.WriteLine(b);
            }

            //myDict.TryAdd("b", 4); // Extention method , Not supported here for now

            Console.WriteLine();
        }
        static void SortedList()
        {
            // How is this useful? when you have sortedDictionary? -> Red-Black self balancing tree O(log n)
            // Maybe because it's contiguous in memory? The only valid advantage

            // Insertion sort
            SortedList<string, int> sl = new SortedList<string, int> { {"a",1},{ "c", 3 },{ "b", 2 } };
            // Binary search
            sl.ContainsKey("b");
            Console.WriteLine(sl.IndexOfKey("b")); // at 1 index not 2 (Insertion)

            Console.WriteLine();
        }
        static void HashTable()
        {
            // Dictionary before Generic Classes -> Hold value and keys as Objects
            Hashtable hashtable = new Hashtable();
            hashtable.Add("a", 1);   // String,int
            hashtable.Add('b', 1.5); // char,double

            foreach (var entry in hashtable.Keys)
            {
                Console.WriteLine(entry); // char.ToString() - int.ToString() - Object.ToString() is called here
            }
            Console.WriteLine();
        }
        static void HashSet()
        {
            HashSet<string> strings = new HashSet<string>(); // Unique 
            // Same concept as Dictionary with no values to the keys 

            strings.Add("a");
            strings.Add("b");
            strings.Add("c");

            if (!strings.Add("a"))
            {
                Console.WriteLine("Already 'a' there");

            }
            foreach (var s in strings)
            {
                Console.WriteLine(s);
            }
            var strings2 = new HashSet<string>() { "b", "c","e"};

            strings.UnionWith(strings2);
            strings.IntersectWith(strings2);


            Console.WriteLine();

        }
        static void ArrayList()
        {
            // Before Generic Classes
            ArrayList arr = new ArrayList() { "a", 45, 4.6, 'c', null, new Employee { Name = "Name" } };

            // the is keyword
            // the as keyword
            foreach (object item in arr)
            {
                if (item is Employee emp)
                {
                    Console.WriteLine(emp.Name);
                }
                else if (item is string s)
                {
                    Console.WriteLine(s);
                }
                else
                {
                    Console.WriteLine($"Other type: {item?.GetType().Name ?? "null"}");
                }
            }
            Console.WriteLine();
        }

        static void Enumerable()
        {
            // Can only do collection methods
            ICollection<string> collection = new List<string> { "abc", "abcd", "abcde", "afaf" };
            // Can only do enumerable methods
            IEnumerable<string> enumerable = collection;

            // IEnumerable<T> >> ICollection<T> >> IList<T>

            // Non-Generic
            ICollection collection1 = new ArrayList();
            IEnumerable enumerable1 = collection1;
        }
        static void Enumerator()
        {
            List<string> strings = new List<string> { "abc", "abcd", "abcde", "afaf" };

            // How for each works
            List<string>.Enumerator it = strings.GetEnumerator();
            while (it.MoveNext()) 
            {
                Console.WriteLine(it.Current);
            }

            Console.WriteLine();
        }
        static void IteratorMethod()
        {
            // Used with get accessor 

            foreach(var num in GetEvenInRange(10,100))
            {
                // .MoveNext -> Calls the iterator method
                Console.WriteLine(num);
            }

            Console.WriteLine();

            IEnumerable<int> GetEvenInRange(int min, int max)
            {
                for (int i = min; i <= max; i++)
                {
                    if(i % 2 == 0) yield return i;
                }
            }
        }
        static void ImplementingICollection()
        {
            // Works because it's now a collection and we provided the Add Method
            // Collection Initialization - Add()
            MyStringCollection stringCollectoin = new MyStringCollection
            {
                "one",
                "two",
                "three"
            };
            // Works because it's an Enumerable also - GetEnumerator()
            foreach(var s in stringCollectoin)
            {
                Console.WriteLine(s);
            }
            Console.WriteLine();
        }
        static void IEquatable()
        {
            // Implement Employee.Equal() from IEquatable Interface
            // if not then it uses system.object.equal(object) -> return true is same object in memory
            List<Employee> employees = new List<Employee>
            {
                new Employee{Id = 100, Name = "John1",Email = "John1@gmail.com"},
                new Employee{Id = 101, Name = "John2",Email = "John2@gmail.com"},
                new Employee{Id = 102, Name = "John3",Email = "John3@gmail.com"}
            };

            Employee otherEmployee = new Employee { Id = 100, Name = "John1", Email = "John1@gmail.com" };

            Console.WriteLine("Contain: " + employees.Contains(otherEmployee)); 

            Console.WriteLine();
        }
        static void IComparable()
        {
            List<Employee> employees = new List<Employee>
            {
                new Employee{Id = 104, Name = "John",Email = "john1@gmail.com"},
                new Employee{Id = 109, Name = "Amr",Email = "amr2@gmail.com"},
                new Employee{Id = 101, Name = "Mohamed",Email = "mohamed22@gmail.com"}
            };

            // Works after Implementing IComparable in the Type The List holds
            employees.Sort(); // By Id
            Print(employees);

            // What if you want to change that? Use IComperable of where you define a method that compares (a,b) of that type
            // Here is a good way of doing it
            var comparer = new CustomEmployeeComparer(CustomEmployeeComparer.SortByType.Name); // By Name
            employees.Sort(comparer);
            Print(employees);

            // Use Comparison Lambda Expression
            employees.Sort((a, b) => (a.Id > b.Id) ? 1 : (a.Id < b.Id) ? -1 : 0); // By Id
            Print(employees);

            Console.WriteLine();

            void Print(List<Employee> employeesList) { 
                foreach (var employee in employeesList) Console.WriteLine(employee);
            }
        }
        static void Main(string[] args)
        {
            List();
            Dictionary();
            SortedList(); // I don't about this
            HashSet();

            // Old - Non-Generic
            HashTable();
            ArrayList();

            Enumerable();
            Enumerator();
            IteratorMethod();

            ImplementingICollection();
            // ImplementingIList() // -> Same thing but add more methods a List could do (IndexOf - this[] - .. )

            // IList -> Could I Implement Linked List with it?
            // Yes, But's it's not expected for anyone using it
            // List is intended to be accessed in O(1) - Random Access
            // 
            // Ai: Interfaces express behavioral expectations, not just method names.
            // violate the Principle of Least Surprise.

            IEquatable();
            IComparable();

        }

        
    }
}
