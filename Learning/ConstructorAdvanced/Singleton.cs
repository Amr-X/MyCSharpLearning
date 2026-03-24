using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace ConstructorAdvanced
{
    internal class Singleton
    {
        // One instance and one instance only
        public int Data { get; set; }
        private static Singleton m_instance; // Holds the Instance
        // Private Constructor
        private Singleton(int data)
        {
            Data = data;
        }

        // Why static? Because there is no object before creation
        static public Singleton GetInstance(int data) 
        {
            if (m_instance == null) {
                Console.WriteLine("First Singleton Object Created");
                m_instance = new Singleton(data);
            }
            else
            {
                Console.WriteLine($"can't Instantiate more than one object of this class");
            }
            return m_instance;
        }
    }
}
