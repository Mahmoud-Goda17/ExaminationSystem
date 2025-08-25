using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Contracts;
using Services.Abstraction;
using Shared;
using Shared.InstructorDtos;

namespace Services
{
    public class InstructorService(IInstructorRepository repository) : IInstructorService
    {
        public async Task<IEnumerable<InstructorDtos>> GetAllInstructorAsync()
        {
            var Instructors= await repository.GetAllAsync();
            var result = Instructors.Select(x => new InstructorDtos
            {
                FullName = x.FullName,
            }).ToList();
            return result;
        }
        public async Task<InstructorDtos?> GetInstructorByIdAsync(int id)
        {
            var Instructor= await repository.GetAsync(id);
            if (Instructor is null) return null;
            var result = new InstructorDtos()
            {
                FullName = Instructor.FullName,
            };
            return result;
        }

        public async Task<InstructorWithCourse?> GetInstructorWithCourseAsync(int id)
        {
            var Instructor = await repository.InstructorWithCoursesAsync(id);
            if (Instructor is null) return null;
            var result = new InstructorWithCourse()
            {
                FullName = Instructor.FullName,
                courseForInstructors = Instructor.Courses.Select(C=> new CourseForInstructor
                {
                    Name = C.Name,
                }).ToList()
            };

            return result;
        }


        public async Task<int> AddInstructorAsync(AddUpdateDeleteInstructorDto addUpdateDeleteInstructorDto)
        {
            var Instructor=addUpdateDeleteInstructorDto.ToInstructor();
            await repository.AddAsync(Instructor);
            return await repository.SaveChangesAsync();
        }
        public async Task<int> UpdateInstructorAsync(AddUpdateDeleteInstructorDto addUpdateDeleteInstructorDto)
        {
            var Instructor = addUpdateDeleteInstructorDto.ToInstructor();
             repository.Update(Instructor);
            return await repository.SaveChangesAsync();
        }

        public async Task<int> DeleteInstructorAsync(AddUpdateDeleteInstructorDto addUpdateDeleteInstructorDto)
        {
            var Instructor = addUpdateDeleteInstructorDto.ToInstructor();
             repository.Delete(Instructor);
            return await repository.SaveChangesAsync();
        }



    }
}
