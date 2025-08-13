using System;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using AppointmentMS.DataAccess.DataAccess;

namespace AppointmentMS.DataAccess.Repositories
{
    public interface IGenericRepository<TEntity>
    {
        Task Insert(TEntity entity, CancellationToken cancellationToken = default);
        IQueryable<TEntity> Get(Expression<Func<TEntity, bool>> filter,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy, CancellationToken cancellationToken = default, params string[] includeProperties);

        Task<IEnumerable<TEntity>> GetAsync(Expression<Func<TEntity, bool>> filter,
                    Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy, CancellationToken cancellationToken = default, params string[] includeProperties);
    }

    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
    {
        private readonly AppointmentMSDbContext _db;
        internal DbSet<TEntity> _dbSet;

        public GenericRepository(AppointmentMSDbContext context)
        {
            _db = context;
            _dbSet = context.Set<TEntity>();
        }

        public virtual async Task Insert(TEntity entity, CancellationToken cancellationToken = default)
        {
            await _dbSet.AddAsync(entity, cancellationToken);

        }

        public virtual IQueryable<TEntity> Get(Expression<Func<TEntity, bool>> filter,
          Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy, CancellationToken cancellationToken = default, params string[] includeProperties)
        {
            IQueryable<TEntity> query = _dbSet;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }

            return (orderBy != null ? orderBy(query) : query);
        }

        public virtual async Task<IEnumerable<TEntity>> GetAsync(Expression<Func<TEntity, bool>> filter,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy, CancellationToken cancellationToken = default, params string[] includeProperties)
        {
            IQueryable<TEntity> query = _dbSet;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }

            return await (orderBy != null ? orderBy(query).ToListAsync(cancellationToken) : query.ToListAsync(cancellationToken));

        }
    }
}

