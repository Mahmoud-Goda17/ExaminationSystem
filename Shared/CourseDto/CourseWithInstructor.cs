using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.CourseDto
{
   public class CourseWithInstructor
    {
        public string Name { get; set; }
        public InstructorForCourse instructorForCourse { get; set; }

    }
}
