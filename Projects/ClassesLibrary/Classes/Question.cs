using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassesLibrary
{
    public class Question : IQuestion
    {
        public string QuestionText { get; set; }
        public List<IOption> Options { get; set; }
        public char Answer { get; set; }
        public char StudentAnswer { get; set; }

        public Question(string questionText, List<IOption> options, char answer, char studentAnswer = '\0')
        {
            QuestionText = questionText;
            Options = options;
            Answer = answer;
            StudentAnswer = studentAnswer;
        }

    }
}
