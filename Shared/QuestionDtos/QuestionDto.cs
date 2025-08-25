using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enums;

namespace Shared.QuestionDtos
{
    public class QuestionDto
    {
        public string Text { get; set; }
        public Level Level { get; set; }
        public decimal Score { get; set; }

    }
}
