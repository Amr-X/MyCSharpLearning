using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main
{
    internal class Question
    {
        public string questionText;
        public string optionA;
        public string optionB;
        public string optionC;
        public string optionD;
        private char validAnswer;
        private static char defaultAnswer;

        static Question()
        {
            defaultAnswer = 'x';
        }

        public Question()
        {
            questionText = null;
            optionA = null;
            optionB = null;
            optionC = null;
            optionD = null;
            validAnswer = defaultAnswer;
        }

        public Question(string questionText,string optionA,string optionB,string optionC,string optionD,char validAnswer)
        {
            this.questionText = questionText;
            this.optionA = optionA;
            this.optionB = optionB;
            this.optionC = optionC;
            this.optionD = optionD;

            // Only accept a,b,c,d
            char answer = char.ToLower(validAnswer);
            if (answer == 'a' || answer == 'b' || answer == 'c' || answer == 'd')
                this.validAnswer = answer;
            else this.validAnswer = defaultAnswer;
        }
        public Question(string questionText,string optionA,string optionB,string optionC,string optionD)
        :this(questionText,optionA,optionB,optionC,optionD,defaultAnswer){}
        public Question(string questionText)
            : this(questionText, null, null, null, null, defaultAnswer) { }

        public bool AreOptionsValid()
        {
            int count = 0;
            if (optionA != null) count++;
            if (optionB != null) count++;
            if (optionC != null) count++;
            if (optionD != null) count++;

            return count >= 2;
        }
    }
}
