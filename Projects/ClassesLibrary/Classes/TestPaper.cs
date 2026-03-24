using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassesLibrary
{
    public class TestPaper : ITestPaper
    {
        static uint m_TestId = 1;

        public uint TestPaperID { get; set; } // Why i can't private it
        public string TestPaperTitle { get; set; }
        public List<IQuestion> Questions { get; set; }

        public TestPaper( string testPaperTitle, List<IQuestion> questions)
        {
            TestPaperID = m_TestId++;
            TestPaperTitle = testPaperTitle;
            Questions = questions;
        }
    }
}
