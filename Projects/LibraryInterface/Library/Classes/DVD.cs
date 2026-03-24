using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace Library.Classes
{
    internal class DVD:ILoanable
    {
        private const int _loanableDays = 7;

        public string Director {  get; set; }
        public string Title { get; set; }
        public int LengthInMinutes { get; set; }

        public DVD(string director, string title, int lengthInMinutes)
        {
            Director = director;
            Title = title;
            LengthInMinutes = lengthInMinutes;
        }
        // ILoanable
        public string Borrower {  get; set; }
        public DateTime BorrowedDate { get; set; }

        public TimeSpan LoanPeriod { get
            {
                return BorrowedDate - DateTime.Now;
            }
        }

        public void Borrow(string name)
        {
            if(Borrower == null)
            {
                Borrower = name;
                Console.WriteLine("This DVD borrowed to " + Borrower);
            }
            else Console.WriteLine("Already borrowed by " + Borrower);
        }
        public void Return()
        {
            if(Borrower == null)
            {
                Console.WriteLine("No one borrowed this DVD yet");
            }
            else
            {
                Borrower = null;
                Console.WriteLine("This DVD has been returned");
            } 

        }


    }
}
