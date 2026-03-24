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
            // Person person = new Person(); // Abstract Class Can't be inherited

            Employee e = new Employee("John",10,"Dep.");
            e.Info();
            e.Walk(); // Person.Walk is shared among any type that inherit Person (Shared Functionality)

            string[] subjects = new string[] { "Programming", "Math" };
            Student s = new Student("John", 10, subjects);
            s.Info();
            s.Walk();

            // Can have reference to interface 
            // Run-Time Polymorphism
            IPerson p = new Student_("d",10);
            p.Age++;

            //////////////////////////////////

            // Testing Multiple Inheritance

            // Think of it this way: We are viewing the object from other perspectives


            // Employee as a person
            IPerson emp = new Employee_("d", 10, 10);
            emp.Introduce();
            emp.Walk();
            emp.Run(); // IPerson

            // Employee as a worker
            IWorker emp1 = new Employee_("d",10,10);
            emp1.Work();
            emp1.Run(); // IWorker


            // Employee as and Actual Employee -> I know. It gives me headache too.
            Employee_ emp2 = new Employee_("d",10,10);
            emp2.Run(); // Normal Employee_ Method .Run()

            /*
            // Very Good Example To Understand
            ReportGenerator report = new ReportGenerator();
 
            This would cause a compiler error because Log is not a public member of the class.
            Why? ReportGenerator.Log() is not provided here
            report.Log("My message"); // ERROR!
           
            To call the methods, you must first cast the object to the specific interface.
            IFileLogger fileLogger = report;
            fileLogger.Log("File log entry."); // Output: Writing to file: File log entry.
             
            IDatabaseLogger dbLogger = report;
            dbLogger.Log("Database log entry."); // Output: Writing to database: Database log entry.
            */
        }
    }
}
