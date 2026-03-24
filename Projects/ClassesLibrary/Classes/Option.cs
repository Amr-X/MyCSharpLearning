using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassesLibrary
{
    public class Option : IOption
    {
        public static char[] letters = new char[] { 'A', 'B', 'C', 'D' };

        private static int i = 0;
        static char GetNextLetter()
        {
            char result = letters[i];
            i = (i + 1) % letters.Length;
            return result;
        }
        public char OptionCharacter { get; set; }
        public string OptionText { get; set; }

        public Option(string optionText)
        {
            OptionCharacter = GetNextLetter();
            OptionText = optionText;
        }
        public override string ToString() => $"{OptionCharacter}. {OptionText}.";
    }
}
