using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enums;

namespace Shared.QuestionDtos
{
    public class AddUpdateDeleteQuestionDto
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public string Text { get; set; }
        public Level Level { get; set; }
        public decimal Score { get; set; }
        public int InstructorId { get; set; }
        public int CoursesId { get; set; }

    }
}
