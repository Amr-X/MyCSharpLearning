using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassesLibrary
{
    public interface ITestPaper
    {
        uint TestPaperID { get; set; }
        string TestPaperTitle { get; set; }
        List<IQuestion> Questions { get; set; }

    }
}
