using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Classes
{
    internal interface ILoanable
    {
        string Borrower {  get; set; }
        DateTime BorrowedDate {  get; set; }
        TimeSpan LoanPeriod { get;}

        void Borrow(string name);
        void Return();
    }
}
