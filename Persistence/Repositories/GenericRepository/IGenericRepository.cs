using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Persistence.Repositories.GenericRepository
{
    public interface IGenericRepository<TContext, TEntity> 
        where TContext : DbContext
        where TEntity : class
    {
        Task Create(TEntity entity);
        Task<TEntity?> GetById(Guid id);
        Task<List<TEntity>> GetAllByTopOrderBy<TKey>(Expression<Func<TEntity, bool>> condition, 
            int total, 
            bool isDescending,
            Expression<Func<TEntity, TKey>> orderByColumn);
        Task<List<TEntity>> GetAllTopOrderBy<TKey>(int total,
            bool isDescending,
            Expression<Func<TEntity, TKey>> orderByColumn);
        Task Update(TEntity entity);
        Task Delete(Guid id);
    }
}
