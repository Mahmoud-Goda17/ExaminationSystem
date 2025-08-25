using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class StudentExams : BaseEntity
    {
        public DateTime? SubmitedAt { get; set; }
        public decimal Score { get; set; }
        public Students Student { get; set; }
        public int StudentId { get; set; }
        public Exams Exam { get; set; }
        public int ExamId { get; set; }
        public ICollection<StudentAnswer> studentAnswers { get; set; } = new HashSet<StudentAnswer>();


    }
}
