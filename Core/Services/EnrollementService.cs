using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Contracts;
using Services.Abstraction;
using Shared.CourseDto;
using Domain.Models;
namespace Services
{
    public class EnrollementService(IStudentRepository repository) : IEnrollementService
    {
        public async Task<bool> EnrollmentStudentToCourseAsync(int StudentId, int CourseId)
        {
            var student = await repository.GetStudentWihCourseAsync(StudentId);
            if (student is null) return false;
            if (student.StudentCourses.Any(SC => SC.CourseId == CourseId))
               return false;
            student.StudentCourses.Add(new StudentCourses
            {
                CourseId = CourseId,
                StudentId = StudentId,
            });
            await repository.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<CourseDto?>> GetStudentEnrollementAsync(int StudentId)
        {
            var student = await repository.GetStudentWihCourseAsync(StudentId);
            if(student is null) return Enumerable.Empty<CourseDto?>();
            return student.StudentCourses.Select(SC=>new CourseDto
            {
                Name=SC.Course.Name,
            }).ToList();
        }

        public async Task<bool> UnEnrollmentStudentFromCourseAsync(int StudentId, int CourseId)
        {
            var student = await repository.GetStudentWihCourseAsync(StudentId);
            if (student is null) return false;
            var enrollment = student.StudentCourses.FirstOrDefault(SC => SC.CourseId == CourseId);
            if (enrollment is null) return false;
            student.StudentCourses.Remove(enrollment);
            await repository.SaveChangesAsync();
            return true;
        }
    }
}
