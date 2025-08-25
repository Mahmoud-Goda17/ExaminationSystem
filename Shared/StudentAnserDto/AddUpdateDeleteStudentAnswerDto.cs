using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.StudentAnserDto
{
    public class AddUpdateDeleteStudentAnswerDto
    {
        public bool IsCorrected { get; set; }

        public int ChoiceId { get; set; }
        public int ExamId { get; set; }
        public int StudentID { get; set; }
        public int QuestionId { get; set; }
        public int Id { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public bool? IsDeleted { get; set; }

    }
}
