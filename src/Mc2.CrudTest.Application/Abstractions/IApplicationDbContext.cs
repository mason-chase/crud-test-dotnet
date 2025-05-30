using Mc2.CrudTest.Domain.Customers;
using Microsoft.EntityFrameworkCore;

namespace Mc2.CrudTest.Application.Abstractions
{
    public interface IApplicationDbContext
    {
        DbSet<Customer> Customers { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
