using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Shared.StudentDtos;

namespace Shared
{
    public static class StudentExtinition
    {
        public static Students TOStudent(this AddUpdateDeleteStudentDto dto)
        {
            var student = new Students()
            {
                Id = dto.Id,
                FullName = dto.FullName,
                CreatedAt = dto.CreatedAt,
                CreatedBy = dto.CreatedBy,
                UpdatedAt = dto.UpdatedAt,
                UpdatedBy = dto.UpdatedBy,
                IsDeleted = dto.IsDeleted,
            };
            return student;
        }
    }
}
