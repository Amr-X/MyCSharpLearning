using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace Library.Classes
{
    internal class CD:ILoanable
    {
        private const int _loanableDays = 14;

        public string Artist {  get; set; }
        public string Title { get; set; }
        public int NumberOfTracks{ get; set; }

        public CD(string director, string title, int numberOfTracks)
        {
            Artist = director;
            Title = title;
            NumberOfTracks = numberOfTracks; 
        }
        // ILoanable
        public string Borrower {  get; set; }
        public DateTime BorrowedDate { get; set; }

        public TimeSpan LoanPeriod {  
            get
            {
                return BorrowedDate - DateTime.Now;
            }
        }

        public void Borrow(string name)
        {
            if (Borrower == null)
            {
                Borrower = name;
                Console.WriteLine("This CD borrowed to " + Borrower);
            }
            else Console.WriteLine("Already borrowed by " + Borrower);
        }
        public void Return()
        {
            if (Borrower == null)
            {
                Console.WriteLine("No one borrowed this CD yet");
            }
            else
            {
                Borrower = null;
                Console.WriteLine("This CD has been returned");
            }

        }


    }
}
