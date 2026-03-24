using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace Program
{
    internal class Program
    {
        enum MyEnum {RED=3,BLUE,YELLOW};
        static void Main(string[] args)
        {
            // optional<int> c++ -> Nullable<int> C# -> int? -> C# Sugar Coating

            // Structures Can't be null Unless they become nullable -> Simple idea Struct { Type value; bool Exist;}
            Nullable<int> n = 2;
            n = null;

            int? x = null;
            if (x.HasValue) Console.WriteLine(x.Value);
            else Console.WriteLine("Value doesn't exist.");

            // Simpler way -> Null Coalescing
            Console.WriteLine(x??-1); // x if exist -1 if it doesn't.

            x = 2;
            // x.Value = 5; // Error
            Console.WriteLine(x);

            // Null Propagation
            string s = null;
            s.ToLower(); // Throws NullReferenceException

            // Avoid s.Method() is s == null
            //(referenceVariable == null)? null : referenceVariable.fieldName;
            if (s != null) s = s.ToLower();
            s = s?.ToLower();

            //  product discount_percentage
            //  A                       0
            //  B                     NULL

            // 0 → This product has no discount
            // NULL → We don’t know the discount yet / it hasn’t been set
        }
    }
}

