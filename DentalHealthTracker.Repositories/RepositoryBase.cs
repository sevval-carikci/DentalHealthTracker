using DentalHealthTracker.Repositories.Contracts;
using DentalHealthTracker.Repositories.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalHealthTracker.Repositories
{
    public abstract class RepositoryBase<T> : IRepositoryBase<T>
    where T : class
    {
        protected readonly RepositoryContext _context;

        protected RepositoryBase(RepositoryContext context)
        {
            _context = context;
        }

        public void Create(T entity)
        {
            _context.Set<T>().Add(entity);
        }

        public void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
        }

        public IQueryable<T> FindAll(bool trackChanges)
        {
            return !trackChanges
                ? _context.Set<T>().AsNoTracking()
                : _context.Set<T>();
        }

        public T? FindByCondition(System.Linq.Expressions.Expression<Func<T, bool>> expression, bool trackChanges)
        {
            return !trackChanges
                ? _context.Set<T>()
                    .Where(expression)
                    .AsNoTracking()
                    .SingleOrDefault()
                : _context.Set<T>()
                    .Where(expression)
                    .SingleOrDefault();
        }

        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
        }
    }
}