using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Contracts;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Presistence.Data;

namespace Presistence.Repositories
{
    public class ExamRepository : GenericRepository<Exams>, IExamRepository
    {
        private readonly ExamenationSystemDbContext _dbContext;

        public ExamRepository(ExamenationSystemDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Exams?> GetExamWithCourseAndExamQuestion(int id)
        {
            return await _dbContext.exams
                .Include(E => E.Course)
                .ThenInclude(C => C.Questions)
                .Include(E => E.ExamQuestions)
                .FirstOrDefaultAsync(e => e.Id == id);  
        }

        public async Task<Exams?> GetExamWithCourseAsync(int id)
        {
            return await _dbContext.exams
                .Include(E=>E.Course)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<Exams?> GetExamWithQuestionsAsync(int id)
        {
            return await _dbContext.exams
                .Include(E=>E.ExamQuestions)
                .ThenInclude(EQ=>EQ.Question)
                 .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<Exams?> GetExamWithStudentAsync(int id)
        {
            return await _dbContext.exams
                .Include(E=>E.StudentExams)
                .ThenInclude(SE=>SE.Student)
                .FirstOrDefaultAsync (e => e.Id == id);
        }
        public async Task<StudentExams?> GetLastStudentExamAsync(int studentId)
        {
            return await _dbContext.StudentExams
                .Include(se => se.Exam)
                .Include(se => se.Student)
                .Where(se => se.StudentId == studentId && se.SubmitedAt != null)
                .OrderByDescending(se => se.SubmitedAt)
                .FirstOrDefaultAsync();
        }
        public async Task<StudentExams?> GetSpecificResultAsync(int studentId, int examId)
        {
            return await _dbContext.StudentExams
                .Include(se => se.Exam)
                .Where(se => se.StudentId == studentId && se.ExamId == examId && se.SubmitedAt != null)
                .FirstOrDefaultAsync();
        }

        public Task<StudentExams?> GetStudentExamAsync(int studentId, int examId)
        {
            return _dbContext.StudentExams
                .Include(Se => Se.studentAnswers)
                .ThenInclude(SA => SA.Question)
                .ThenInclude(Q => Q.Choices)
                .FirstOrDefaultAsync(se => se.StudentId == studentId && se.ExamId == examId);
        }
    }
}
