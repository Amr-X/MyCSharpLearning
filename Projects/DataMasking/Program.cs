using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DataMasking
{
    internal class Program
    {
        // Why /b? So when we have 2313123(123-45-6789)1213123 it doesn't work - It will match the (inner text here) We don't want that
        static string socialSecurityPattern = @"\b\d{3}-(\d{2})-\d{4}\b";
        const int SocialMiddleGroup = 1;

        static string creditCardPattern = @"\b(\d{4}-){3}(\d{4})\b";
        const int creditLastGroup = 2;

        // Didn't know Replace exist until I figured it out somehow
        static string MaskSocialSecurity(string input)
        {
            // some text here 123-45-6789 some text here
            return Regex.Replace(input,socialSecurityPattern,$"XXX-${SocialMiddleGroup}-XXX");
        }
        static string MaskCreditCard(string input)
        {
            // some text here 1234-5678-9012-3456 some text here
            return Regex.Replace(input,creditCardPattern,$"XXXX-XXXX-XXXX-${creditLastGroup}");
        }
        static string MaskData(string input)
        {
            // My credit card number is XXXX-XXXX-XXXX-3456 and my social security number is XXX-45-XXXX
            input = MaskCreditCard(input);
            input = MaskSocialSecurity(input);
            return input;
        }
        static void Main(string[] args)
        {

            // Reading 3 Lines to test it
            int i = 3;
            while(i-- > 0)
            {
                string input = Console.ReadLine().Trim();
                Console.WriteLine(MaskData(input));
            }

        }
    }
}
