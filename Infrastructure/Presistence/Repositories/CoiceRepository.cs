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
    public class ChoiceRepository : GenericRepository<Choices>, IChoiceRepository
    {
        private readonly ExamenationSystemDbContext _dbContext;

        public ChoiceRepository(ExamenationSystemDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Choices?> GetChoicesWithQuestionAsync(int id)
        {
            return await _dbContext.Choices
                .Include(C => C.Question)
                .FirstOrDefaultAsync(C=>C.Id==id);
        }
    }
}
