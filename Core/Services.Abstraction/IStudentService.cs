using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.StudentDtos;

namespace Services.Abstraction
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentDto?>> GetAllStudentAsync();
        Task<StudentDto?> GetStudentByIdAsync(int id);
        Task<StudentWithCourseDto?> GetStudentWithCourseAsync(int id);
        Task<StudentWithExamDto?> GetStudentWithExamAsync(int id);
        Task<int> AddStudentAsync(AddUpdateDeleteStudentDto addUpdateDeleteStudentDto);
        Task<int> UpdateStudent(AddUpdateDeleteStudentDto addUpdateDeleteStudentDto);
        Task<int> DeleteStudent(AddUpdateDeleteStudentDto addUpdateDeleteStudentDto);

    }
}
