using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Library.Classes
{
    internal class Book:ILoanable,IPrintable
    {
        private const int _loanableDays = 21;

        public string Author { get; set; }
        public string Title { get; set; }
        public int ISBN { get; set; }
        public Book(string author,string title,int isbn) {
           Author = author;
            Title = title;
            ISBN = isbn; 
        }


        // Loanable
        public string Borrower { get; set; }
        public DateTime BorrowedDate { get; set; }
        public TimeSpan LoanPeriod { 
            get
            {
                return BorrowedDate - DateTime.Now;
            }
        }
        public void Borrow(string name)
        {
            if(Borrower == null)
            {
                Borrower = name;
                Console.WriteLine("This book borrowed to " + Borrower);
            }
            else Console.WriteLine("Already borrowed by " + Borrower);
        }
        public void Return()
        {
            if (Borrower == null)
            {
                Console.WriteLine("No one borrowed this Book yet");
            }
            else
            {
                Borrower = null;
                Console.WriteLine("This Book has been returned");
            }

        }

        // Printable
        public void Print()
        {
            Console.WriteLine($"Book Info:\nAuthor: {Author}\nTitle: {Title}\nISBN: {ISBN}");
            if(Borrower != null)
                Console.WriteLine($"Borrowed by: {Borrower} For {LoanPeriod} Days");
        }

    }
}
