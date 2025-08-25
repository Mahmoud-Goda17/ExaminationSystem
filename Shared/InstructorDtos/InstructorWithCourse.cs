using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.InstructorDtos
{
    public class InstructorWithCourse
    {
        public string FullName { get; set; }
        public List<CourseForInstructor> courseForInstructors { get; set; }=new List<CourseForInstructor>();
    }
}
