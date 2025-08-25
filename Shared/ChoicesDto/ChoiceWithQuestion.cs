using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.ChoicesDto
{
    public class ChoiceWithQuestion
    {
        public string Text { get; set; }
        public bool IsCorrect { get; set; }
        public QuestionForChoice questionForChoice { get; set; }
    }
}
