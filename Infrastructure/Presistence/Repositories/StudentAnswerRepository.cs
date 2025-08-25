using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Contracts;
using Domain.Models;
using Presistence.Data;

namespace Presistence.Repositories
{
    public class StudentAnswerRepository:GenericRepository<StudentAnswer>,IStudentAnswerReposatory
    {
        private readonly ExamenationSystemDbContext _dbContext;

        public StudentAnswerRepository(ExamenationSystemDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
