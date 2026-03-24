using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassesLibrary
{
    public interface IStudent
    {
        uint StudentID { get; set; }
        string StudentName { get; set; }
        List<ITestPaper> TestPapers { get; set; }

        bool TakeExam();
        void AddTestPaper(ITestPaper testPaper);
    }
}
