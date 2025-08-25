using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.CourseDto
{
    public class CourseWithStudent
    {
        public string Name { get; set; }
        public List<StudetForCourse> studetForCourses { get; set; }
    }
}
