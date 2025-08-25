using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enums;

namespace Shared.ExamDto
{
    public class ExamWithQuestions
    {
        public string Title { get; set; }
        public int TotalQuestion { get; set; }
        public ExamType Type { get; set; }
        public List<QuestionForExam> questionForExams { get; set; }
    }
}
