using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegatesEvents
{
    internal class Camera
    {
        // Event handler
        public void Record()
        {
            Console.WriteLine("Camera starts recording...");
        }
    }
}
