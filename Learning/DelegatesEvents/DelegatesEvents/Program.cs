using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static Library.MyMath;

namespace DelegatesEvents
{
    // System.delegate

    // Simply put, Delegates are a method representation class
    // This line means -> I need a delegate that represent a method that takes 2 int's and return int
    public delegate int Del(int a, int b);
    internal class Program
    {
        // Think function pointer - Functor C++
        static void Delegates()
        {
            Del myDelegate = new Del(Add);
            // Del myDelegate2 = new Del(Increment); Doesn't match
            // Del myDelegate3 = new Del(IsEqual);   Doesn't match
            myDelegate.Invoke(10, 10);


            // MultiDelegates -> Bunch of delegates(method1,method2,...)
            myDelegate += Subtract;

            // [Add(a,b),subtract(a,b)]
            int value = myDelegate.Invoke(10, 20);
            Console.WriteLine(value);

            // Two methods are Invoked here: 1.Add 2.Subtract
            // Do we get 10+20 = 30 or 10-20 = -10?

            // Last invoked method's return type is returned -> -10; 


            int x = 10; // Access local variables by reference
            Del newdel1 = delegate(int a, int b){ return a * b * x; }; // Unnamed method
            Del newdel2 = (int a, int b) => { return a * b * x; }; // Lambda  -> Use this
            Del newDel = (a,b) => a * b * x; // Returns the value of the expression
        }
        static void Events()
        {
            // Events

            // Publisher
            Button button = new Button();

            {
                // Subscriber
                Bell bell = new Bell();
                // Subscribe to Publisher
                button.Handle += bell.Ring; // Reference to bell object's method

                button.Click();

                // Make sure to unsubscribe if object ref dies
                button.Handle -= bell.Ring; // Read below as if this line doesn't exist
            } // bell ref dies here But bell doesn't get GCed -> Something is referencing it (button.delegte)

            button.Click(); // Can still reach bell

            // One more
            Camera camera = new Camera();
            button.Handle += camera.Record;

            button.Click();


            // One more (Anonymous Method)
            // Return type is based on the delegate type in the button class -> Void
            button.Handle += delegate (/*params*/)
            {
                Console.WriteLine("Anonymous Method Event Handler.");
            };

            // One more (Lambda Expression)
            button.Handle += (/*params*/) => {
                Console.WriteLine("Lambda Event Handler.");
                // return void;
            };

        }
        static void SwitchExpresion()
        {
            int operation = 1;
            string result = null;

            // Old
            switch (operation)
            {
                case 1: result = "1";break;
                case 2: result = "2";break;
                case 3: result = "3";break;
                default: result = "none";break;
            }

            // Update to 8.0 C# 
            result = operation switch
            {
                1 => "1",
                2 => "2",
                3 => "3",
                _ => "none"
            };


        }
        static void CallBack(Action method)
        {
            Console.WriteLine("Long running task here.");
            Console.WriteLine("Task done in 100s.");

            // Hey I'm Done
            method?.Invoke();
        }
        static bool PluggableMethod(int a, Predicate<int> IsATrue)
        {
            return IsATrue.Invoke(a);
        }

        // Expression bodied member -> I don't know what the hell is that name
        // Arrow Function
        static bool PluggableMethodE(int a, Predicate<int> IsATrue) => IsATrue.Invoke(a);
        static void Main()
        {
            Delegates();

            Events();

            SwitchExpresion();

            // Notify
            CallBack(() => { Console.WriteLine("Work is done in CallBack"); });

            // Controls behavior
            // Changes the logic of how the method should behave
            bool result = PluggableMethod(10, (c) => c >= 0);

        }
    }
}
