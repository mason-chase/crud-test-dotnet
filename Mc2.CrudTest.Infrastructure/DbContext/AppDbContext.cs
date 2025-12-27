using Mc2.CrudTest.Core.Domain.Entities;
using Mc2.CrudTest.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Mc2.CrudTest
{
    public class AppDbContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; }
        public DbSet<EventData> Events { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.PhoneNumber).HasMaxLength(20);
                entity.Property(c => c.DateOfBirth)
                    .HasColumnType("date")
                    .HasConversion(
                        v => v.Date, // Store only the date part
                        v => DateTime.SpecifyKind(v, DateTimeKind.Utc)); 
                entity.HasIndex(c => c.Email).IsUnique();
                entity.HasIndex(c => new { c.FirstName, c.LastName, c.DateOfBirth }).IsUnique();
                entity.Ignore(c => c.Events);
            });


            modelBuilder.Entity<EventData>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Data).HasColumnType("jsonb");
                entity.Property(e => e.Type).IsRequired();
                entity.Property(e => e.Timestamp).IsRequired();
            });

        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var aggregates = ChangeTracker.Entries<AggregateRoot>().Where(e => e.Entity.Events.Any()).Select(e => e.Entity);
            var result = await base.SaveChangesAsync(cancellationToken);
            foreach (var aggregate in aggregates)
            {
                aggregate.ClearEvents();
            }
            return result;
        }
    }
}
