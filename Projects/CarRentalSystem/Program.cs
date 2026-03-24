using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem
{
    class Car
    {
        public string Model {  get; set; }  
        public decimal RentPrice { get; set; }
        public bool Rented {  get; set; }

        public Car() { }
        public Car(string model, decimal rentPrice, bool rented = false)
        {
            Model = model;
            RentPrice = rentPrice;
            Rented = rented;
        }

        public bool Return()
        {
            if (Rented)
            {
                Rented = false;
                return true;
            }
            else
                return false;
        }
        public bool Rent()
        {
            if (!Rented)
            { 
                Rented = true;
                return true;
            }
            else
                return false;
        }
        public override string ToString() => $"{Model} (Rental price: {RentPrice}/day) - {(Rented?"Rented":"Available")}";
    }


    internal class Program
    {
        // Global Static Shared Variables -> Global Variables

        // You can avoid by creating a MenuSystem class that handles that for us - But don't want to complicate this
        static string[] MainMenuOptions = { "Rent car", "Return car", "View all cars", "Exit" };
        // Only 3 static slots for the cars
        static Car[] cars = new Car[]
        {
                new Car() { Model = "Toyota Corolla", RentPrice = 100 },
                new Car() { Model = "Honda Civic", RentPrice = 180 },
                new Car() { Model = "Ford Mustang", RentPrice = 101 }    
        };

        public enum MenuOption
        {
            Rent = 1,
            Return,
            ViewCars,
            Exit
        }

        static void ShowMenu(string title, string[] options = null)
        {
            Console.WriteLine(title);

            if (options != null)
            {
                for (int i = 0; i < options.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {options[i]}");
                }
            }
        }
        static void ShowCars(Car[] cars)
        {
            for (int i = 0; i < cars.Length; i++)
                Console.WriteLine($"{i+1}. {cars[i]}");
        }
        public static void RentMenu()
        {
            ShowMenu("Rent Menu");
            ShowCars(cars);
            int i = GetUserInput("Please enter the ID of the car you want to rent", 1,cars.Length) - 1;
            Car carToRent = cars[i];
            if (carToRent.Rent())
                Console.WriteLine($"{carToRent.Model} rented successfully!");
            else
                Console.WriteLine($"{carToRent.Model} is already rented!");
        }
        public static void ReturnMenu()
        {
            ShowMenu("Return Menu");
            ShowCars(cars);
            int i = GetUserInput("Please enter the ID of the car you want to return:",1,cars.Length) - 1;
            Car carToReturn = cars[i];
            if (carToReturn.Return())
                Console.WriteLine($"{carToReturn.Model} returned successfully!");
            else
                Console.WriteLine($"{carToReturn.Model} is not rented yet!");
        }
        static int GetUserInput(string prompt = null,int start = int.MinValue, int end = int.MaxValue)
        {
            if(prompt != null) Console.WriteLine(prompt);
            int input;
            while (true)
            {
                if (!int.TryParse(Console.ReadLine(), out input)) continue;
                if (!InRange()) continue;
                return input;
            }

            bool InRange() => (input >= start && input <= end) ;
        }
        public static void Decorate(string text)
        {
            int width = text.Length + 4;
            for (int i = 0; i < width; i++)
                Console.Write("-");
            Console.Write("\n");

            Console.WriteLine($"| {text} |");

            for (int i = 0; i < width; i++)
                Console.Write("-");
            Console.Write("\n");
        }
        static void Main(string[] args)
        {
            Decorate("Welcome to the car rental system!");

            MenuOption choice;
            do
            {
                ShowMenu("Main Menu", MainMenuOptions);

                choice = (MenuOption)GetUserInput("Please enter your choice:",1,MainMenuOptions.Length);

                switch (choice)
                {
                    case MenuOption.Rent:
                        RentMenu();
                        break;
                    case MenuOption.Return:
                        ReturnMenu();
                        break;
                    case MenuOption.ViewCars:
                        ShowCars(cars);
                        break;
                    case MenuOption.Exit:
                        break;
                    default:
                        Console.WriteLine("Invalid menu choice");
                        break;
                } 
            }while (choice != MenuOption.Exit);

            Console.WriteLine("Good Bye. Thanks for visiting.");
        }
    }
}
