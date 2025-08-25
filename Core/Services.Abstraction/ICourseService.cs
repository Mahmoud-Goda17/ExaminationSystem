using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.CourseDto;
using Shared.StudentDtos;

namespace Services.Abstraction
{
    public interface ICourseService
    {
        Task<IEnumerable<CourseDto>> GetAllCourseAsync();
        Task<CourseDto?> GetByIdAsync(int id);
        Task<CourseWithInstructor?> GetcourseWithInstructorAsync (int id);
        Task<CourseWithStudent?> GetCourseWithStudentAsync (int id);
        Task<int> AddCourseAsync(AddUpdateDeleteCourseDto addUpdateDeleteCoursetDto);
        Task<int> UpdateCourse(AddUpdateDeleteCourseDto addUpdateDeleteCoursetDto);
        Task<int> DeleteCourse(AddUpdateDeleteCourseDto addUpdateDeleteCoursetDto);

    }
}
