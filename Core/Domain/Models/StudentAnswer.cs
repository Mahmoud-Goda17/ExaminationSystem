using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class StudentAnswer : BaseEntity
    {
        public bool IsCorrected { get; set; }
        public Questions Question { get; set; }
        public int QuestionId { get; set; }
        public StudentExams StudentExam { get; set; }

        public int StudentID { get; set; }
        public int ExamId { get; set; }

        public Choices Choice { get; set; }
        public int ChoiceId { get; set; }

    }
}
