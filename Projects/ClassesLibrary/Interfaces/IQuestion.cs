using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassesLibrary
{
    //public enum Answer
    //{
    //    None,
    //    A,
    //    B,
    //    C,
    //    D
    //}
    public interface IQuestion
    {
        string QuestionText { get; set; }
        List<IOption> Options { get; set; }
        char Answer { get; set; }
        char StudentAnswer { get; set; }

    }
}
