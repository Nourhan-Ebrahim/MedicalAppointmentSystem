using Domain.Contracts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presistence.Data.Repositories
{
    public class GenericRepository<TEntity, TKey>(ApplicationDbContext _dbContext) : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public async Task AddAsync(TEntity entity)
           => await _dbContext.Set<TEntity>().AddAsync(entity);   
        

        public void Delete(TEntity entity)
      =>_dbContext.Set<TEntity>().Remove(entity);
        public async Task<IEnumerable<TEntity>> GetAllAsync(bool asNoTracking = false)
       => asNoTracking ? await _dbContext.Set<TEntity>().AsNoTracking().ToListAsync() :
            await _dbContext.Set<TEntity>().ToListAsync();

        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> specifications)
        
       =>   await  SpecifcationEvalutor.CreateQuery(_dbContext.Set<TEntity>(), specifications).ToListAsync();

      

        public async Task<TEntity?> GetByIdAsync(TKey Id)
            =>await _dbContext.Set<TEntity>().FindAsync(Id);

        public async Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> specifications)
=>await SpecifcationEvalutor.CreateQuery(_dbContext.Set<TEntity>(), specifications).FirstOrDefaultAsync();

        public async Task UpdateAsync(TEntity entity)
        {
            _dbContext.Set<TEntity>().Update(entity);
            await _dbContext.SaveChangesAsync();
        }

    }
}
    