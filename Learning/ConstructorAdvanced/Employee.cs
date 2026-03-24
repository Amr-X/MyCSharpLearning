using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace ConstructorAdvanced
{
    internal class Employee
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public int Age { get; private set; }
        public decimal Salary { get; private set; }
        public DateTime DateJoined { get; private set; }


        // Called Master Constructor
        public Employee(int id, string name, int age,decimal salary, DateTime dateJoined)
        {
            Console.WriteLine("Master Constructor is running");

            Id = id;
            Name = name;
            Age = age;
            Salary = salary;
            DateJoined = dateJoined;
            
            // Some validation to any Employee here if you want like age 
        }

        // Any other constructor

        // Note: The Master Constructor works first before this constructor body
        public Employee(int id, string name,int age) : this(id, name,age,3000,DateTime.Now)
        {
            Console.WriteLine("Other Constructor is running");
        }


        public override string ToString() => $"Id: {Id},Name: {Name},Age: {Age},Salary: {Salary},JoinedDate: {DateJoined}";

    }
}
