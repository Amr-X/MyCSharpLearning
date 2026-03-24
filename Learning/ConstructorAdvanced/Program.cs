using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConstructorAdvanced
{

    internal class Program
    {

        static void ConstructorChaining()
        {
            Employee e = new Employee(100, "John", 10); // Calls the master constructor first given some default arguments
            Console.WriteLine(e);
            Console.WriteLine();
        }
        static void SingletonPattern()
        {
            // Singleton s = new Singleton(); // I can't - Private

            int someData = 100;
            Singleton s = Singleton.GetInstance(someData);
            // After Usage


            // Let's create other one
            int otherData = 19;
            Singleton otherS = Singleton.GetInstance(otherData);  // Returns Same object above

            Console.WriteLine($"Are Same object? : {(otherS.Equals(s)?"Yes":"No")}");

            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            // Two things
            // 1. Constructor chaining
            // 2. Private Constructor (Singleton pattern)

            ConstructorChaining();
            SingletonPattern();
        }
    }
}
