using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    public class Student:Person
    {
        protected string[] _subjects = new string[10];

        public Student(string name,int age, string[] subjects)
        :base(name,age){
            _subjects = subjects;
        }

        public override void Info()
        {

            Console.WriteLine($"Student Info:\nID: {Id}\nName: {Name}\nAge: {Age}");
            Console.Write("Subjects: ");
            foreach(string sub in _subjects)
            {
                Console.Write($"{sub} ");
            }
        }

    }
}
