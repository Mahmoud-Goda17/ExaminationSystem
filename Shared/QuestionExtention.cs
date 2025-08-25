using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Shared.QuestionDtos;

namespace Shared
{
    public static class QuestionExtention
    {
       public static Questions ToQuestion(this AddUpdateDeleteQuestionDto dto)
        {
            return new Questions()
            {
                Id = dto.Id,
                IsDeleted = dto.IsDeleted,
                CreatedAt = dto.CreatedAt,
                CreatedBy = dto.CreatedBy,
                UpdatedAt = dto.UpdatedAt,
                UpdatedBy = dto.UpdatedBy,
                Level = dto.Level,
                Score = dto.Score,
                Text = dto.Text,
                CoursesId = dto.CoursesId,
                InstructorId = dto.InstructorId,
                

            };
        }
    }
}
