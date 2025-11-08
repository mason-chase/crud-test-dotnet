using Mc2.CrudTest.Presentation.Shared.Kernel.Entities;
using Microsoft.EntityFrameworkCore;

namespace Mc2.CrudTest.Presentation.Server.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Customer> Customers => Set<Customer>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasIndex(c => new { c.FirstName, c.LastName, c.DateOfBirth })
                      .IsUnique();

                entity.OwnsOne(c => c.Email, email =>
                {
                    email.Property(e => e.Value)
                         .HasColumnName("Email")
                         .IsRequired();

                    email.HasIndex(e => e.Value)
                         .IsUnique();
                });

                entity.Property(c => c.PhoneNumber)
                      .HasColumnName("PhoneNumber")
                      .IsRequired();

                entity.OwnsOne(c => c.BankAccountNumber, bank =>
                {
                    bank.Property(b => b.Value)
                        .HasColumnName("BankAccountNumber")
                        .IsRequired();
                });
            });
        }
    }
}
