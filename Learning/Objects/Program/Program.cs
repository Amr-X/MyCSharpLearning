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
            // Everything is object
            object ob = -1;
            object o = new Person("a",10);
            object o2 = new Person("a",10);
            // I have overridden all of those
            Console.WriteLine(o.GetType().Name);
            Console.WriteLine(o.GetHashCode()); // Hash code for any object 
            Console.WriteLine(o.Equals(o2)); // Two Different objects in memory by default -> In the object class
            Console.WriteLine(o.ToString());
            Console.WriteLine(ob); // Console.WriteLine() Takes Object as param since Person is object it works what it does is it class obj.Tostring and print it


            // Boxing -> To Heap
            int x = 120;
            object ox = x; 
            // stack -> x[120] - heap -> ox[120] copy of x

            // Unboxing -> From Heap
            object ox2 = 5; // 5 lives in heap
            int x2 = (int)ox2; // as if ox2 is int not object type then it copies it to stack
            // You can't do
            // int x3 = (int)"stirng"; It checks first if we can do the convertion
            // int x4 = (int)null;

            // How is this fucking useful?
            // The most common historical example was with non-generic collections.
            System.Collections.ArrayList list = new System.Collections.ArrayList();
            list.Add(456); // Boxing occurs here! 456 is put in a box on the heap.
        }
    }
}
