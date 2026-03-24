using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassesLibrary
{
    public interface IOption
    {
        char OptionCharacter { get; set; }
        string OptionText { get; set; }
    }
}
