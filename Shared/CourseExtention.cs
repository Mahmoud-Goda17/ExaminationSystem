using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Shared.CourseDto;

namespace Shared
{
    public static class CourseExtention
    {
        public static Courses ToCourse (this AddUpdateDeleteCourseDto dto)
        {
            return new Courses()
            {
                Id = dto.Id,
                Name = dto.Name,
                IsDeleted = dto.IsDeleted,
                CreatedAt = dto.CreatedAt,
                CreatedBy = dto.CreatedBy,
                UpdatedAt = dto.UpdatedAt,
                UpdatedBy = dto.UpdatedBy,
                InstructorId = dto.InstructorId,

            };
        }
    }
}
