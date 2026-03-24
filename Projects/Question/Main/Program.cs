using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Question question1 = new Question();
            Question question2 = new Question("Text Question");
            Question question3 = new Question("Text Question", "A", "B", "C", "D",'B');
            Question question4 = new Question("Text Question", "A", "B", "C", "D");
        }
    }
}
