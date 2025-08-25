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
    public class StudentRepository :GenericRepository<Students>, IStudentRepository
    {
        private readonly ExamenationSystemDbContext _dbContext;

        public StudentRepository(ExamenationSystemDbContext dbContext):base(dbContext) 
        {
            _dbContext = dbContext;
        }
        public async Task<Students?> GetStudentWihCourseAsync(int id)
        {
               return await _dbContext.Students
                     .Include(S => S.StudentCourses)
                     .ThenInclude(SC => SC.Course)
                     .FirstOrDefaultAsync(C => C.Id == id);

        }
        public async Task<Students?> GetStudentWihExamAsync(int id)
        { 
            return await _dbContext.Students
                .Include(S=>S.StudentExams)
                .ThenInclude (SC => SC.Exam)
                .FirstOrDefaultAsync (C => C.Id == id);
        }
    }
}
