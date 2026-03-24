using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program
{

    class DebitCard
    {
        private string _pin;
        public string Pin
        {
            set
            {
                // If it's string representation of a digit and has 4 or 6 Length
                if(int.TryParse(value,out _) && (value.Length == 4 || value.Length == 6)) _pin = value;
            }
            get
            {
                return _pin;
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            DebitCard debitCard = new DebitCard();
            Console.WriteLine(debitCard.Pin);
            debitCard.Pin = "12f3";
            Console.WriteLine(debitCard.Pin);
            debitCard.Pin = null;
            Console.WriteLine(debitCard.Pin);
            debitCard.Pin = "12345";
            Console.WriteLine(debitCard.Pin);
            debitCard.Pin = "123456";
            Console.WriteLine(debitCard.Pin);
            debitCard.Pin = "1234";
            Console.WriteLine(debitCard.Pin);

        }
    }
}
