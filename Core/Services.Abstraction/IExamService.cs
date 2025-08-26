using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Shared.ExamDto;
using Shared.QuestionDtos;
using Shared.StudentDtos;

namespace Services.Abstraction
{
    public interface IExamService
    {
        Task<IEnumerable<ExamDto>> GetAllExamsAsync();
        Task<ExamDto?> GetExamByIdAsync(int id);
        Task<ExamWithCourse?> GetExamWithCourseAsync(int id);
        Task<ExamWithStudents?> GetExamWithStudentsAsync(int id);
        Task<ExamWithQuestions?> GetExamWithQuestionsAsync(int id);
        Task<int> AddExamAsync(AddUpdateDeleteExamDto addUpdateDeleteExamDto);
        Task<int> UpdateExam(AddUpdateDeleteExamDto addUpdateDeleteExamDto);
        Task<int> DeleteExam(AddUpdateDeleteExamDto addUpdateDeleteExamDto);
        Task<bool> AddQuestionsToExamManualyAsync(int Examid, List<AddUpdateDeleteQuestionDto> addUpdateDeleteQuestionDtos);
        Task<bool> ReplaceQuestionsExamAsync(int Examid, List<AddUpdateDeleteQuestionDto> addUpdateDeleteQuestionDtos);
        Task<bool> StartExamAsync(int ExanId, int StudentId);
        Task<StudentExamResultDto?> GetLastResultAsync(int studentId);
        Task<StudentExams?> GetSpecificResultAsync(int studentId, int examId);
        Task<bool> SubmitExamAsync(int examId, int studentId);
        Task<bool> GenerateQuestionsToExamAutomatically(int Examid);

    }
}
