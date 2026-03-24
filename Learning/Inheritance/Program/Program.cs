using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person p = new Person("John",10);
            p.Introduce(); // Works as expected

            Employee e = new Employee(100, "John", 10, "Dep.");
            e.Introduce(); // Calls Person.Introduce(); Because there is no Employee.Introduce


            // ****After Method hiding****  -- Adding Employee.Introduce that hides Person.Introduce
            Person p1 = new Person("John",10);
            p1.Introduce();  // Works as expected

            Employee e1 = new Employee(100, "John", 10, "Dep.");
            e1.Introduce();  // Compiler sees Employee type and can know that we want Employee.Introduce

            // The problem comes when we want polymorphic behavior

            Person p2 = e1; // Yes, This is okay - Employee is a person
            p2.PrintInfo(); // This is a person ref to employee We want Employee.PrintInfo
            // But, No compiler doesn't know what is the actual object being referenced to here
            // So, It calls Person.PrintInfo

            // ****After Method Overriding****
            p2.PrintInfo(); // Compiler can see that Introduce is virtual method which could be different based on the actual object that is referenced to



        }
    }
}
