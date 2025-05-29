using Mc2.CrudTest.Application.Abstractions;
using Mc2.CrudTest.Domain.Customers;
using Microsoft.EntityFrameworkCore;

namespace Mc2.CrudTest.Infrastructure
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        public DbSet<Customer> Customers => Set<Customer>();

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            => base.SaveChangesAsync(cancellationToken);
    }

}
