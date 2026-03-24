using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    public abstract class Person
    {
        protected static int _current_id = 0;
        protected int Id { get; private set; }

        protected string Name { get; set; }
        protected int Age { get; set; }


        protected Person(string name, int age)
        {
            Id = _current_id++;
            Name = name;
            Age = age;
        }

        // No Implementation here - A concrete class overrides this method
        public abstract void Info(); 
        // You can have non-abstract methods in an abstract method
        public void Walk()
        {
            Console.WriteLine("Person Walking...");
        }

    }
}
