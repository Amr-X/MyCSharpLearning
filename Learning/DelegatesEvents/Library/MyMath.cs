using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public class MyMath
    {
        static public int Add(int a, int b)
        {
            int c = a + b;
            return c;
        }
        static public int Subtract(int a, int b)
        {
            int c = a - b;
            return c;
        }

        static public bool IsEqual(int a, int b)
        {
            return a == b;
        }
        static public int Increment(int a)
        {
            return a + 1;
        }
    }
}
