using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Instructor : BaseEntity
    {
        public string FullName{ get; set; }
        public ICollection<Courses> Courses { get; set; } = new HashSet<Courses>();//Navigation Property
        public ICollection<Questions> Questions { get; set; } = new HashSet<Questions>(); //Navigation Property



    }
}
