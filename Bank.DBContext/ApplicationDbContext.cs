using Bank.DBContext.EntityConfiguration;
using Bank.Domain.Customers;
using Microsoft.EntityFrameworkCore;

namespace Bank.DBContext;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :
           base(options) { }

    public DbSet<Customer> Customers { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new CustomerConfiguration());
    }
}
