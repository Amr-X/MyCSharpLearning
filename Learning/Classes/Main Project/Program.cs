using ClassLibrary;
using System;
using System.Diagnostics.SymbolStore;
using System.Globalization;
using System.Runtime.InteropServices;
namespace Main_Project
{
    internal class Program
    {

        static void f()
        {
            // Classes are Treated Like Pointers/References
            Customer myCustomer = new Customer(10, "Amr");
            // We have only one customer in memory
            Customer other = myCustomer;
            // Same Customer. Just pointed and being used by other (reference variable)


            // Is this the same with primitive types?
            // NO
            // Structs are Treated like normal Stack vairables
            int x = new int(); // Still on stack - NOT HEAP!
            int y = x; // Other Vairable y on Stack too
            y = 11;
            Console.WriteLine(x); 
        }

        static Employee GetEmployeeInfo()
        {
            // No Error checking
            Console.WriteLine("Enter Employee Info:");

            Console.Write("Employee Name: ");
            string empName = Console.ReadLine();
            Console.Write("Employee SalaryPerHour: ");
            int salaryPerHour = Convert.ToInt32(Console.ReadLine());
            Console.Write("Employee NoOfWorkingHours: ");
            int noOfWH = Convert.ToInt32(Console.ReadLine());
            return new Employee(empName,salaryPerHour,noOfWH);
        }
        static void Main(string[] args)
        {


            bool stop = false;
            while (!stop)
            {
                Employee myEmployee = GetEmployeeInfo();
                Console.WriteLine(myEmployee); // Used Object.ToString();
                Console.WriteLine("Do you want to continue to next employee? (y/n)");
                if (Console.ReadLine().ToString().ToLower() != "y") stop = true;
                Console.Clear();
            }

        }
    }
}
