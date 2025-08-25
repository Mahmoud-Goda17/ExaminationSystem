using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Choices : BaseEntity
    {
        public string Text { get; set; }
        public bool IsCorrect{ get; set; }

        public Questions Question { get; set; }
        public int QuistionId { get; set; }
        public ICollection<StudentAnswer> studentAnswers { get; set; } = new HashSet<StudentAnswer>();


    }
}
