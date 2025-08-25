using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.CourseDto;

namespace Services.Abstraction
{
    public interface IEnrollementService
    {
        Task<bool> EnrollmentStudentToCourseAsync(int StudentId, int CourseId);
        Task<IEnumerable<CourseDto?>> GetStudentEnrollementAsync(int StudentId);
        Task<bool> UnEnrollmentStudentFromCourseAsync(int StudentId, int CourseId);

    }
}
