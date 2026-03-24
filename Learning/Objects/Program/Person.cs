using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    internal class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person(string name = "", int age = 0)
        {
            // Person will be on the stack
            // So you have to initialize every field
            Name = name;
            Age = age;
        }
        // Person is object

        // Override both Equal and GethashCode -> For Dictionary lookups
        public override bool Equals(object obj)
        {
            // My Custom logic 
            Person p = (Person) obj; // p = obj as Person
            if(Name != p.Name) return false;
            else if(Age != p.Age) return false;
            return true;
        }
        // Yes, It must be static -> Ignore if right or wrong I'm just showing operator overloading
        static public bool operator== (Person p,Person p2) { return p.Name == p2.Name; }
        static public bool operator!= (Person p,Person p2) { return !(p == p2); }
        public override int GetHashCode()
        {
            return Name.GetHashCode() ^ Age.GetHashCode(); // Ignore my implementation
        }
         public override string ToString()
        {
            return $"Name: {Name}\nAge: {Age}";
        }

    }
}
