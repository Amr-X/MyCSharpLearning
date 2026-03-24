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

            // Very Important to know.
            // Person isn't created on the heap
            // But on the Stack - Structure Instance
            // It's Just the syntax
            Person a;
            Person d = new Person();

            Person c= new Person {Name ="A",Age =10};
            Person p = new Person("a", 10);

            // Structure Types
            Person copyOfC = c; // Copies the fields - Also when passed to functions
            System.Int32 i = 0;
            int it = 0;
            123.ToString();

            // Reference Types 
            string s = "text"; // -> "text"
            string refTos = s; // -----^       both are the same


        }
    }
}
