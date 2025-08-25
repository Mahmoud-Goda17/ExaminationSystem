using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Contracts;
using Services.Abstraction;
using Shared;
using Shared.CourseDto;

namespace Services
{
    public class CourseService(ICourseRepository repository) : ICourseService
    {
        public async Task<IEnumerable<CourseDto>> GetAllCourseAsync()
        {
            var Courses= await repository.GetAllAsync();
            var result = Courses.Select(c => new CourseDto
            {
                Name = c.Name,
            }).ToList();
            return result;
        }
        public async Task<CourseDto?> GetByIdAsync(int id)
        {
            var Course= await repository.GetAsync(id);
            if (Course is null) return null;
            var result = new CourseDto()
            {
                Name = Course.Name,
            };
            return result;
        }
        public async Task<CourseWithInstructor?> GetcourseWithInstructorAsync(int id)
        {
            var Course = await repository.CourseWithInstructorAsync(id);
            if (Course is null) return null;
            var result = new CourseWithInstructor()
            {
                Name = Course.Name,
                instructorForCourse = new InstructorForCourse()
                {
                    FullName = Course.Instructor.FullName
                }


            };
            return result;
        }
        public async Task<CourseWithStudent?> GetCourseWithStudentAsync(int id)
        {
            var Course= await repository.CourseWithStudentAsync(id);
            if (Course is null) return null;
            var result = new CourseWithStudent()
            {
                Name = Course.Name,
                studetForCourses = Course.StudentCourses.Select(Sc => new StudetForCourse
                {
                    FullName = Sc.Student.FullName,
                }).ToList()
            };
            return result;
        }



        public async Task<int> AddCourseAsync(AddUpdateDeleteCourseDto addUpdateDeleteCoursetDto)
        {
            var Course= addUpdateDeleteCoursetDto.ToCourse();
             await repository.AddAsync(Course);
            return await repository.SaveChangesAsync(); 
        }
        public async Task<int> UpdateCourse(AddUpdateDeleteCourseDto addUpdateDeleteCoursetDto)
        {
            var Course = addUpdateDeleteCoursetDto.ToCourse();
            repository.Update(Course);
            return await repository.SaveChangesAsync();


        }

        public async Task<int> DeleteCourse(AddUpdateDeleteCourseDto addUpdateDeleteCoursetDto)
        {
            var Course = addUpdateDeleteCoursetDto.ToCourse();
            repository.Delete(Course);
            return await repository.SaveChangesAsync();

        }



    }
}
