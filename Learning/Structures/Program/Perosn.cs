using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    // Very simple class
    // Some fields and methods 
    // No need for inheritance nor polymorphism
    // Just a collection of fields related to each other 
    // Value-type -> Stored in the stack
    internal struct Person
    {
        // Just to know Default access modifier is public
        public string Name {  get; set; }
        public int Age { get; set; }

        // By Default exist
        // public Person() { };
        // Name = null
        // Age = 0;
        
        // What is the default value for reference field?

        public Person(string name,int age)
        {
            // Person will be on the stack
            // So you have to initialize every field
            Name = name;
            Age = age;
        }
    }
    // Provides Getter's only 
    internal readonly struct StructureGetOnly { };
}
