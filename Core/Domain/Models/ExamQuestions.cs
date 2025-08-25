using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class ExamQuestions : BaseEntity
    {
        public Exams Exam { get; set; }
        public int ExamId { get; set; }
        public Questions Question { get; set; }
        public int QuestionId { get; set; }

    }
}
