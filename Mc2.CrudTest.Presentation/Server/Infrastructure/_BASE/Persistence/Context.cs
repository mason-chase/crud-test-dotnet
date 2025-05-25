using System.Reflection;
using Mc2.CrudTest.Presentation.Server.Domain.Customers.Entities;
using Microsoft.EntityFrameworkCore;

namespace Mc2.CrudTest.Presentation.Server.Infrastructure._BASE.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(builder);
    }
}