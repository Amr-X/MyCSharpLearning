using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main
{
    internal class Convertion
    {
        static void Main()
        {
            int int_value = 10;
            byte byte_value = 10;
            // A lower sized value to a big value can be done implicitly
            long boolean_value = int_value;
            short short_value = byte_value;
            // or, Do it explicitly for clarity, Or to actually change 
            boolean_value = (long)int_value;

            ///////////////////////////////
            long long_value = long.MaxValue; // 11111111111111111111111111111111111111111111 64-bits
            // This can't fit in an int
            // Do Explicit casting and compromise the data loss
            int long_to_int = (int)long_value; // 111111111111111111111111111111 32-bits => -1

            ////////////////////////////////
            // Method Conversion -> Class Convert
            /*
             * hey are highly optimized and can handle many different types of conversions,
             * including conversions between custom types such as DateTime.
             * They also provide error handling capabilities
             */
            double double_value = 9.7;
            int doulbe_to_int = Convert.ToInt32(double_value); // 10 Rounds it up
            int doulbe_to_int_ex = (int)double_value; // 9
        }

    }
}
