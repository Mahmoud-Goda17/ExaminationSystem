using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Contracts;
using Services.Abstraction;
using Shared;
using Shared.StudentAnserDto;

namespace Services
{
    public class StudentAnswerService(IStudentAnswerReposatory reposatory): IStudentAnswerService
    {
        public async Task<StudentAnswerDto?> GetStudentAnsweByIdAsync(int id)
        {
            var studentAnswer= await reposatory.GetAsync(id);
            if (studentAnswer is null) return null;
            var result = new StudentAnswerDto()
            {
                IsCorrected = studentAnswer.IsCorrected,
            };
            return result;
        }


        public async Task<int> AddStudentAnsweAsync(AddUpdateDeleteStudentAnswerDto addUpdateDeleteStudentAnswerDto)
        {
            var studentanswer= addUpdateDeleteStudentAnswerDto.ToStudentAnswer();
            await reposatory.AddAsync(studentanswer);
            return await reposatory.SaveChangesAsync();
        }
        public async Task<int> UpdateStudentAnswe(AddUpdateDeleteStudentAnswerDto addUpdateDeleteStudentAnswerDto)
        {
            var studentanswer = addUpdateDeleteStudentAnswerDto.ToStudentAnswer();
            reposatory.Update(studentanswer);
            return await reposatory.SaveChangesAsync() ;

        }

        public async Task<int> DeleteStudentAnswe(AddUpdateDeleteStudentAnswerDto addUpdateDeleteStudentAnswerDto)
        {
            var studentanswer = addUpdateDeleteStudentAnswerDto.ToStudentAnswer();
            reposatory.Delete(studentanswer);
            return await reposatory.SaveChangesAsync();
        }


    }
}
