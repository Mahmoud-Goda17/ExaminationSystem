using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enums;

namespace Domain.Models
{
    public class Questions : BaseEntity
    {
        public string Text { get; set; }
        public Level Level { get; set; }
        public decimal Score { get; set; }
        public Instructor Instructor { get; set; } 
        public int InstructorId { get; set; } 
        public ICollection<ExamQuestions> ExamQuestions { get; set; } = new HashSet<ExamQuestions>();
        public ICollection<Choices> Choices { get; set; } = new HashSet<Choices>();
        public ICollection <StudentAnswer> studentAnswers { get; set; }= new HashSet<StudentAnswer>();
        public Courses course { get; set; }
        public int CoursesId { get;set; }


    }
}
