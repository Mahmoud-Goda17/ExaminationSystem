using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Shared.StudentAnserDto;

namespace Shared
{
    public static class StudentAnswerExtention
    {
        public static StudentAnswer ToStudentAnswer(this AddUpdateDeleteStudentAnswerDto dto)
        {
            return new StudentAnswer
            {
                Id = dto.Id,
                ExamId = dto.ExamId,
                ChoiceId = dto.ChoiceId,
                CreatedAt = dto.CreatedAt,
                CreatedBy = dto.CreatedBy,
                IsCorrected = dto.IsCorrected,
                IsDeleted = dto.IsDeleted,
                QuestionId = dto.QuestionId,
                UpdatedAt = dto.UpdatedAt,
                UpdatedBy = dto.UpdatedBy,
                StudentID = dto.StudentID,

            };
        }
    }
}
