using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    public class Person
    {
        protected static string _defaultName;
        protected string _name;
        protected int _age;

        public string Name { get; set; }
        public int Age { get; set; }

        static Person() { 
            _defaultName = string.Empty;
        }
        public Person()
        {
            _name = string.Empty;
            _age = 0;
        }
        public Person(string name,int age) { 
            _name = name;
            _age = age;
        }

        public void Introduce()
        {
            Console.WriteLine($"Hello, I'm {Name} and I'm {Age} Years-old.");
        }

        // Any class inherit this should override it to it's own functionality
        // "I am aware that a derived class might want to provide its own version of this method."
        public virtual void PrintInfo()
        {
            Console.WriteLine($"_name: {_name}\n_age: {_age}");
        }

    }

    public sealed class Employee : Person // No one inherit Employee
    {
        // Private Fields Doesn't get inherited even - Not just accessing
        private int _id;
        private string _dep;

        public int ID
        {
            get
            {
                return _id;
            }
            set
            {
                if(value >= 0)
                {
                    _id = value;
                }
            }
        }
        public string Department { get; set; }

        public Employee()
        :base(){ // By Default calls Parameter-less constructor 
            _dep = "";
        }
        public Employee(int id,string name,int age,string dep)
        :base(name,age){
            _id = id;
            _dep = dep;
        }

        // Can you call Introduce? Yes it will be inherited
        // But clearly It works as if employee was a person
        // What if I want to extend it's functionality?

        // Method hiding
        public new void Introduce()
        {
            // This means we have two methods now
            // Base.Introduce(); and this.Introduce();
            // Compiler knows which to call by the ref type (static)
            Console.WriteLine($"Hello, I'm {Name} and I'm {Age} Years-old. Works in {Department}");
        }

        // Method Overriding
        // "I am intentionally replacing the implementation of the base class's virtual method."
        public override void PrintInfo()
        {
            // How is this different?
            // See Main Program class
            Console.WriteLine($"Hello, I'm {Name} and I'm {Age} Years-old. Works in {Department}");
        }
    }

}
