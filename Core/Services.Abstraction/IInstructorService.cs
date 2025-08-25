using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.InstructorDtos;

namespace Services.Abstraction
{
    public interface IInstructorService
    {
        Task<IEnumerable<InstructorDtos>> GetAllInstructorAsync();
        Task<InstructorDtos?> GetInstructorByIdAsync(int id);
        Task<InstructorWithCourse?> GetInstructorWithCourseAsync(int id);
        Task<int> AddInstructorAsync(AddUpdateDeleteInstructorDto addUpdateDeleteInstructorDto);
        Task<int> UpdateInstructorAsync(AddUpdateDeleteInstructorDto addUpdateDeleteInstructorDto);
        Task<int> DeleteInstructorAsync(AddUpdateDeleteInstructorDto addUpdateDeleteInstructorDto);

    }
}
