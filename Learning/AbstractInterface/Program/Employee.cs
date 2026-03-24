using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    public class Employee:Person
    {
        public string Department {  get; set; }

        public Employee(string name,int age,string department)
        :base(name,age){
            Department = department;

        }

        public override void Info()
        {
            Console.WriteLine($"Employee Info:\nId: {Id}\nName: {Name}\nAge: {Age}");
        }
    }
}
