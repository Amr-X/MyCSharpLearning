using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace Tuples
{
    internal class Program
    {
        internal class Employee
        {
            private int Id {  get; set; }
            private string Name { get; set; }   
            private string Email { get; set; }

            public Employee(int id, string name, string email)
            {
                Id = id;
                Name = name;
                Email = email;
            }
            public void Deconstruct(out int id,out string name)
            {
                id = Id;
                name = Name;
            }


        }
        static void Main(string[] args)
        {
            // How to use something like pair<type,type>? Tuple<type,type>

            // Reference Type on the heap
            Tuple<int, int> position = Tuple.Create(10, 10);
            var position1 = new Tuple<int, int>(10, 10);

            // Accessing them
            int i = position.Item1; // .first
            int j = position.Item2;// .second 


            // Can I chnage the name of the property Item?
            // Yes, Use Value Tuples

            // All are same -> Struct(value) Type on the stack
            (int i, int j) position3 = (10, 10);
            (int, int) p = position3;
            ValueTuple<int,int> po = ValueTuple.Create(10,10);
            // No p.i nor p.j


            // Don't forget that you can use anonymous types also - But use tuples instaed
            var pos = new { i = 10, j = 10 };
            WriteLine(pos.ToString()); // It prints { i = 10, j = 10 }

            // [(0,0),(1,1),...,(10,10)]
            List<(int i, int j)> positions = new List<(int i, int j)>(10);
            for(int k = 0; k <= 10; k++)
            {
                positions.Add((k, k));
            }

            // Decontruction -> auto [varname2,varname2] : vector<pair<type,type>> in C++
            foreach((var value1,var value2) in positions)
            {
                WriteLine($"i:{value1},j:{value2}");
            }

            // Dicard - Don't care about the second item
            (var num1,_,int num2) = Tuple.Create(10, "string", 10);


            // Let's test Deconstruct method
            Employee e = new Employee(100, "name", "name@gmail.com");

            // To make this work define inside the class how to deconstruct it - Here I want the id and name only
            (int id, string name) = e;
            Console.WriteLine(id);
            Console.WriteLine(name);

        }
    }
}