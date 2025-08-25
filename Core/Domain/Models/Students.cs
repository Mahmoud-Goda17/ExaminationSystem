using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Students:BaseEntity
    {
        public string FullName { get; set; }
        public ICollection<StudentCourses> StudentCourses { get; set; } = new HashSet<StudentCourses>();
        public ICollection<StudentExams> StudentExams { get; set; } = new HashSet<StudentExams>();

    }
}
