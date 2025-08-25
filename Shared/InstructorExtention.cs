using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Shared.InstructorDtos;

namespace Shared
{
    public static class InstructorExtention
    {
        public static Instructor ToInstructor(this AddUpdateDeleteInstructorDto dto)
        {
            return new Instructor()
            {
                Id = dto.Id,
                FullName = dto.FullName,
                IsDeleted = dto.IsDeleted,
                CreatedAt = dto.CreatedAt,
                CreatedBy = dto.CreatedBy,
                UpdatedAt = dto.UpdatedAt,
                UpdatedBy = dto.UpdatedBy,
            };
        }
    }
}
