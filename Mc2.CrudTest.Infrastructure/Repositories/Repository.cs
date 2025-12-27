using Mc2.CrudTest.Core.Domain.Entities;
using Mc2.CrudTest.Core.Domain.Exceptions;
using Mc2.CrudTest.Core.Domain.IRepositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Mc2.CrudTest.Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : AggregateRoot
    {
        private readonly Mc2.CrudTest.AppDbContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(Mc2.CrudTest.AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _dbSet = _context.Set<T>() as DbSet<T> ?? throw new InvalidOperationException("DbSet not found");
        }

        public async Task<T> GetByIdAsync(Guid id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity == null)
            {
                if (typeof(T) == typeof(Customer))
                    throw new CustomerNotFoundException(id);
                throw new Exception($"{typeof(T).Name} with ID {id} was not found.");
            }
            return entity;
        }

        public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);

        public Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            return Task.CompletedTask;
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)
            => await _dbSet.AnyAsync(predicate);

        public async Task<List<T>> GetAllAsync() => await _dbSet.ToListAsync();
    }
}