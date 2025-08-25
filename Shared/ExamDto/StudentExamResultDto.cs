using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.ExamDto
{
     public class StudentExamResultDto
    {
        public int ExamId { get; set; }
        public string ExamName { get; set; } = string.Empty;
        public decimal Score { get; set; }
        public DateTime SubmitedAt { get; set; }
        public string StudentName { get; set; } = string.Empty;

    }
}
