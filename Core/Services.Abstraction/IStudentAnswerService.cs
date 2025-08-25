using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.ExamDto;
using Shared.StudentAnserDto;

namespace Services.Abstraction
{
    public interface IStudentAnswerService
    {
        Task<StudentAnswerDto?> GetStudentAnsweByIdAsync(int id);
        Task<int> AddStudentAnsweAsync(AddUpdateDeleteStudentAnswerDto addUpdateDeleteStudentAnswerDto);
        Task<int> UpdateStudentAnswe(AddUpdateDeleteStudentAnswerDto addUpdateDeleteStudentAnswerDto);
        Task<int> DeleteStudentAnswe(AddUpdateDeleteStudentAnswerDto addUpdateDeleteStudentAnswerDto);

    }
}
