using Domain.Contracts;
using Domain.Entities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presistence.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork

    {
        private readonly ApplicationDbContext _dbContext;
        private ConcurrentDictionary<string, object> _repositories;

        public UnitOfWork(ApplicationDbContext dbContext)
        {
           _dbContext = dbContext;
            _repositories = new();
        }
        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        =>(IGenericRepository<TEntity,TKey> )_repositories.GetOrAdd(typeof(TEntity).Name
            ,(_)=>new GenericRepository<TEntity,TKey>(_dbContext));
            //var key=typeof(TEntity).Name;
            //if (_repositories.ContainsKey(key)) {
            //    _repositories[key] = new GenericRepository<TEntity, TKey>(_dbContext);
            //}
            //return (IGenericRepository<TEntity,TKey>) _repositories[key];
        

        public async Task<int> SaveChangesAsync()
        =>await _dbContext.SaveChangesAsync();
    }
}
