using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.StudentDtos
{
    public class StudentWithExamDto
    {
        public string FullName { get; set; }
        public List<ExamForStudentDto> examForStudentDtos { get; set; } = new List<ExamForStudentDto>();
    }
}
