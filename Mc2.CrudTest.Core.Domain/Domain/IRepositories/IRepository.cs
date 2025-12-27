using Mc2.CrudTest.Core.Domain.Entities;
using System.Linq.Expressions;

namespace Mc2.CrudTest.Core.Domain.IRepositories
{
    public interface IRepository<T> where T : AggregateRoot
    {
        Task<T> GetByIdAsync(Guid id);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
        Task<System.Collections.Generic.List<T>> GetAllAsync();
    }
}
