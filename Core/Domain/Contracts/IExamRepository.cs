using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Domain.Contracts
{
    public interface IExamRepository:IGenericRepository<Exams>
    {
        Task<Exams?> GetExamWithCourseAsync(int id);
        Task<Exams?> GetExamWithStudentAsync(int id);
        Task<Exams?> GetExamWithQuestionsAsync(int id);
        Task<StudentExams?> GetLastStudentExamAsync(int studentId);
        Task<StudentExams?> GetSpecificResultAsync(int studentId, int examId);
        Task<StudentExams?> GetStudentExamAsync(int studentId, int examId);
        Task<Exams?> GetExamWithCourseAndExamQuestion(int id);
    }
}
