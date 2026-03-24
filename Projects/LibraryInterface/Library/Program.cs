using Library.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CD cd = new CD("C", "T1", 10);
            DVD dvd = new DVD("D", "T2", 100);
            Book book = new Book("B", "T3", 199);

            book.Borrow("Someone1");
            cd.Borrow("Someone2");
            book.Print();
        }
    }
}
