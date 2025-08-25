using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.StudentDtos
{
    public class StudentWithCourseDto
    {
        public string FullName { get; set; }
        public List<CourseForStudentDto> courseForStudentDtos { get; set; } = new List<CourseForStudentDto>();
    }
}
