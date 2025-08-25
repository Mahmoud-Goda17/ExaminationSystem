using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Courses : BaseEntity
    {
        public string Name { get; set; }
        public Instructor Instructor { get; set; } //Navigation property
        public int InstructorId { get; set; } //FK
        public ICollection<StudentCourses> StudentCourses { get; set; } = new HashSet<StudentCourses>();
        public ICollection<Exams> Exams { get; set; }= new HashSet<Exams>();
        public ICollection<Questions> Questions { get; set; }=new HashSet<Questions>();


    }
}
