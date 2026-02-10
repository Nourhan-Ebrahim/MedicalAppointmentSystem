using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts
{
    public interface IGenericRepository<TEntity,TKey> where TEntity :BaseEntity<TKey>
    {
        //Get All
     Task<IEnumerable<TEntity>> GetAllAsync(bool asNoTracking = false);
        //Get By Id 
        Task<TEntity?> GetByIdAsync(TKey Id);
        //Add
        Task AddAsync (TEntity entity);
        //Update
        Task UpdateAsync(TEntity entity);

        //Delete
        void Delete (TEntity entity);
        Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity,TKey> specifications);
        Task<TEntity?> GetByIdAsync(ISpecifications<TEntity,TKey> specifications);
    }
}
