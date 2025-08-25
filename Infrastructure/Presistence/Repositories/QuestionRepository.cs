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
    public class QuestionRepository : GenericRepository<Questions>, IQuestionRepository
    {
        private readonly ExamenationSystemDbContext _dbContext;

        public QuestionRepository(ExamenationSystemDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Questions?> GetQuestionWithChoiceAsync(int id)
        {
            return await _dbContext.Questions
                   .Include(Q=>Q.Choices)
                   .FirstOrDefaultAsync(q => q.Id == id);
        }
    }
}
