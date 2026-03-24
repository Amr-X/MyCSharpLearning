using MyLibrary;
using System;
using System.Diagnostics;
using System.Diagnostics.SymbolStore;
using System.Threading;

namespace Program
{
    internal class Program
    {
        

        static void Main(string[] args)
        {
            // After this we need OOP Design and Design patterns
            Console.Write($"Hi, I'm {MedicalBot.GetBotName()}.");
            Console.WriteLine("I'm here to help you in your medication.");


            Patient patient = new Patient();
            patient.FillDetails();

            Console.WriteLine("Your prescriptoin based on your age, symptoms and medical history:");
            string prescribtion = MedicalBot.PrescribewMedicatoin(patient);
            Console.WriteLine(prescribtion);

            Console.WriteLine("Thank you for coming.");
        }

    }
}
