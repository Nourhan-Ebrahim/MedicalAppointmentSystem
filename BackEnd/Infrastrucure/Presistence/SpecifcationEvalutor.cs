using Domain.Contracts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presistence
{
    public static class SpecifcationEvalutor
    {
        public static IQueryable<TEntity> CreateQuery<TEntity,Tkey>(IQueryable<TEntity> inputQuery,
            ISpecifications<TEntity,Tkey> specifications) where TEntity : BaseEntity<Tkey>
        {
            var query = inputQuery;
            if (specifications.Criteria is not null)
            {
                query=query.Where(specifications.Criteria);
            }
            if (specifications.IncludeExpression is not null)
            {
                foreach (var include in specifications.IncludeExpression) {
                    query = query.Include(include);
                }
                
            }
            return query;
        }
    }
}
