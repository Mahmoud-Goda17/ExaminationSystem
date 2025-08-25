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
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly ExamenationSystemDbContext _dbContext;

        public GenericRepository(ExamenationSystemDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<TEntity>> GetAllAsync()
        { 
            return await _dbContext.Set<TEntity>().ToListAsync();
        }
        public async Task<TEntity?> GetAsync(int id)
        {
            return await _dbContext.Set<TEntity>().FirstOrDefaultAsync(x => x.Id == id);
        }



        public async Task AddAsync(TEntity entity)
        {
            await _dbContext.AddAsync(entity);
        }
        public async void Update(TEntity entity)
        {
           _dbContext.Update(entity);
        }

        public void Delete(TEntity entity)
        {
            _dbContext.Remove(entity);
        }


        public async Task<int> SaveChangesAsync()
        {
         return await  _dbContext.SaveChangesAsync();
        }

    }
}
