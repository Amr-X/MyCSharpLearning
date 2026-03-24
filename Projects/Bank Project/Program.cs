using System;

namespace Bank_Project
{
    internal class Program
    {
        static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("::Main Menu::");
            Console.WriteLine("1. Customers");
            Console.WriteLine("2. Accounts");
            Console.WriteLine("3. Funds Transfer");
            Console.WriteLine("4. Funds Transfer Statement");
            Console.WriteLine("5. Account Statement");
            Console.WriteLine("0. Exit");
        }
        static int GetChoice()
        {
            Console.WriteLine("Enter Your Choice:");
            int op = -1;
            if(!int.TryParse(Console.ReadLine(), out op) || op > 5 || op < 0)
            {
                Console.WriteLine("Invalid Choice.");
                return -1;
            }
            return op;
        }
        static void ViewOption(int op)
        {
            switch (op)
            {
                case 1:
                    ShowCustomers(); break;
                case 2:
                    ShowAccounts(); break;
                case 3:
                    ShowFunds(); break;
                case 4:
                    ShowFundsStatement(); break;
                case 5:
                    ShowAccountStatement(); break;
            }
            Console.ReadKey();
        }
        static string GetUserName()
        {
            string userName = "";
            while (userName == "")
            {
                Console.Write("Username: ");
                userName = Console.ReadLine();
            }
            return userName;
        }
        static string GetPassword()
        {
            string password = "";
            while (password == "")
            {
                Console.Write("Password: ");
                password = Console.ReadLine();
            }
            return password;
        }
        static void ShowCustomers()
        {
            Console.WriteLine("ShowCustomers");
        }
        static void ShowAccounts()
        {
            Console.WriteLine("ShowAccounts");
        }
        static void ShowFunds()
        {
            Console.WriteLine("ShowFunds");
        }
        static void ShowFundsStatement()
        {
            Console.WriteLine("ShowFundsStatement");
        }
        static void ShowAccountStatement()
        {
            Console.WriteLine("ShowAccountStatement");
        }
        static void Main()
        {
            const string ValidUserName = "Amr";
            const string ValidPassword = "@@";

            Console.WriteLine("*****Bank Login Page****");
            Console.WriteLine("Press anykey to continue.");
            Console.ReadKey();

            Console.WriteLine("Please Enter Your Info:");

            
            string userName = GetUserName();
            string password = GetPassword();

            if(userName == ValidUserName && password == ValidPassword)
            {
                int op = -1;
                do{
                    ShowMenu();
                    op = GetChoice();
                    ViewOption(op);
                }while(op != 0);
            }
            else
            {
                Console.WriteLine("Wrong Info.");
            }

            // Exit
            Console.WriteLine("Thank You for visiting!");
        }
    }
}
