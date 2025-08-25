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
    public class InstructorRepository : GenericRepository<Instructor>, IInstructorRepository
    {
        private readonly ExamenationSystemDbContext _dbContext;

        public InstructorRepository(ExamenationSystemDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<Instructor?> InstructorWithCoursesAsync(int id)
        {
            return await _dbContext.Instructors
                   .Include(I => I.Courses)
                   .FirstOrDefaultAsync(I => I.Id == id);
        }
    }
}
