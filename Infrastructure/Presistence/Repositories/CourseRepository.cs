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
    public class CourseRepository : GenericRepository<Courses>, ICourseRepository
    {
        private readonly ExamenationSystemDbContext _dbContext;

        public CourseRepository(ExamenationSystemDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Courses?> CourseWithInstructorAsync(int id)
        {
            return await _dbContext.Courses
                 .Include(C => C.Instructor)
                 .FirstOrDefaultAsync(C=>C.Id==id);
        }

        public async Task<Courses?> CourseWithStudentAsync(int id)
        {
            return await _dbContext.Courses
                  .Include(C=>C.StudentCourses)
                  .ThenInclude(SC=>SC.Student)
                  .FirstOrDefaultAsync(C => C.Id == id);
        }
    }
}
