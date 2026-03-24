using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegatesEvents
{
    // Delegate that wraps a void method(void)
    internal class Button
    {
        public delegate void DelegateType();


        // Here These methods are referenced here
        private DelegateType _subscribersMethods;

        // Don't use raw Delegates - Instead of 
        public delegate int MathOperation(int a, int b); 

        // Func -> 16 params, one return type
        private Func<int,int,int> _methodsFunc; // last int is return type

        // Action -> 16 prams, No return type
        private Action<int,int> _methodsAction; // No return type

        // Predicate ->
        private Predicate<int> _methodsPredicate; // One param, One boolean retuern type

        // Special Method to encapsulate Delegates
        // EventListener
        public event DelegateType Handle{
            add {
                _subscribersMethods += value;
            }
            remove { 
                _subscribersMethods -= value;
            }
        }

        // Auto-Implemented Events
      // public event DelegateType Handle_;
        // compiler created the _subscribermethods -> Add and Remove accessor automatically

        public void Click()
        {
            Console.WriteLine("Button Clicked.");
            // Notifying Everyone
            _subscribersMethods?.Invoke(); // Maybe no subscribers?

            // Or, 
            // _subscribersMethods(); // could be null
        }
    }
}
