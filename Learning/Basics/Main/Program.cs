using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main
{
    internal class Program
    {
        static void cv()
        {
                byte a = (byte)10; //Convert this value into "short" type (assign into another short type of variable)
                int b = 10; //Convert this value into "short" type (assign into another short type of variable)
                string c = "10.34"; //Convert this value into "double" type using Parse  //Also, convert the same value into "decimal" type  using TryParse
                decimal d = 20.3M; //Convert this value into "string" type (assign into another string type of variable)

                short _a = (short)a;
                short _b = (short)b; // Data loss here if b > short.max_value
                double _c = double.Parse(c);
                double.TryParse(c, out double _c1);
                string _d = Convert.ToString(d);
        }
        static void Main(string[] args)
        {

        }
    }
}
