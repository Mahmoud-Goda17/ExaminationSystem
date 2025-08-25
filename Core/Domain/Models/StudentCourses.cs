using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class StudentCourses : BaseEntity
    {
        public Students Student { get; set; } 
        public int StudentId { get; set; }
        public Courses Course { get; set; }
        public int CourseId { get; set; }

    }
}
