using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Persistence.Repositories.GenericRepository
{
    public class GenericRepository<TContext, TEntity> : IGenericRepository<TContext, TEntity>
        where TContext : DbContext
        where TEntity : class
    {
        private readonly TContext _context;
        private readonly DbSet<TEntity> _dbSet;

        public GenericRepository(TContext context)
        {
            _context = context;
            _dbSet = _context.Set<TEntity>();
        }

        public async Task Create(TEntity entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Guid id)
        {
            var entity = await GetById(id);

            if(entity is not null)
            {
                _dbSet.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<TEntity>> GetAllByTopOrderBy<TKey>(Expression<Func<TEntity, bool>> condition,
            int total,
            bool isDescending,
            Expression<Func<TEntity, TKey>> orderByColumn)
        {
            if (isDescending)
            {
                return await _dbSet
                    .Where(condition)
                    .Take(total)
                    .OrderByDescending(orderByColumn)
                    .ToListAsync();
            }
            
            return await _dbSet
                .Where(condition)
                .Take(total)
                .OrderBy(orderByColumn)
                .ToListAsync();
        }

        public async Task<List<TEntity>> GetAllTopOrderBy<TKey>(int total,
            bool isDescending,
            Expression<Func<TEntity, TKey>> orderByColumn)
        {
            if (isDescending)
            {
                return await _dbSet
                    .Take(total)
                    .OrderByDescending(orderByColumn)
                    .ToListAsync();

            }

            return await _dbSet
                .Take(total)
                .OrderBy(orderByColumn)
                .ToListAsync();
        }

        public async Task<TEntity?> GetById(Guid id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task Update(TEntity entity)
        {
            _dbSet.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }
    }
}
