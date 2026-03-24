using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    // Interface are all pure virtual abstracted methods only
    // Also, Interface can only inherit Interface <==================
    internal interface IPerson
    {
        // Only non-implemented Properties and Methods
        // Public - Abstract by default

        // Properties
        string Name { get; set; } // Why works? Imagine non-implemented GetName(); and SetName();
        int Age { get; set; }


        // No constructor <- Really Important point think about it

        // Abstract Methods
        void Introduce();
        void Walk();
        void Run();

    }

    internal interface IWorker
    {
        int WorkingHours { get; set; }
        // To Show Conflict when Multiple Inheritance
        void Run();

        void Work();
    }


    internal class Employee_ : IWorker, IPerson
    {
        public string Name { get; set; }    
        public int Age { get; set; }
        public int WorkingHours { get; set; }

        public Employee_(string name,int age,int hours) {
            Name = name; Age = age; WorkingHours = hours;
        }
        public void Introduce() // As Person
        {
            Console.WriteLine("Employee Introduce..");

        }
        public void Walk() // As Person
        {
            Console.WriteLine("Employee Walk..");

        }

        // We Have to implement Both IWorker.Run() and IPerson.Run()
        void IWorker.Run()
        {
            Console.WriteLine("Employee Running as Worker.."); 
        }
        void IPerson.Run()
        {
            Console.WriteLine("Employee Running as Person.."); 
        }
        public void Run()
        {
            Console.WriteLine("Employee Running");
        }


        public void Work() // As Employee
        {  
            Console.WriteLine("Employee Working..");
        }

    }


    internal class Student_ : IPerson
    {
        public string Name {  get; set; } // Imagine Implementation of GetName(){//} and SetName(){//}
        public int Age { get; set; }

        public Student_(string name, int age)
        {
            Name = name;
            Age = age;
        }
        // No need for override here
        public void Introduce()
        {
            Console.WriteLine("Student Introduce..");
        }
        public void Walk()
        {
            Console.WriteLine("Student Walking..");
        }
        public void Run()
        {
            Console.WriteLine("Student Running..");
        }
    }
}
