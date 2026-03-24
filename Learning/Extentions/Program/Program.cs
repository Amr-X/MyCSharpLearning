using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Program
{
    // Some Solution is just a static method
    static class utility
    {
        public static bool IsLonger(string s1,string s2)
        {
            return s1.Length > s2.Length;
        }
    }


    internal static class StringExtention{
        // use "this" you call s.IsLonger(s2)
        public static bool IsLonger(this string str1,string str2)
        {
            return str1.Length > str2.Length;
        }

    }

    internal class Program
    {
        static void Main(string[] args)
        {
            string s = "String";
            s.ToLower();

            // I'm don't have the String Class to add something i want like: s.Islonger(s2) 
            // What I have is .dll file contains the compiled Code

            // Normal Method
            utility.IsLonger(s, "String"); // Works but ugly

            // Extensions
            s.IsLonger("ss"); // Works and beautiful

            // Every LINQ method you use on a collection—.Where(), .Select(), .OrderBy(), .ToList()—is an extension method on the IEnumerable<T> interface.




            // auto -> var
            // Compiler deduce it
            var pair = (1, 4); // Like pair
            pair.Item1 = 2;

            // dynamic
            // differs the compile time type check at runtime check
            // "Trust me. Don't check anything I do with this variable right now. We will figure it out at run-time."
            dynamic x = 10;
            x = "string";
            x = new object();
            // Acts as Object class


            // Use cases --  What That even mean?

            // Working with Dynamic Languages: Interacting with libraries from languages like Python or IronRuby.
            // Working with the DOM in HTML: Manipulating HTML elements in certain web contexts.
            // Parsing Dynamic Data Formats: Working with data like JSON where the structure might not be known ahead of time.
            // COM Interop: Interacting with older COM components.

        }
    }
}
