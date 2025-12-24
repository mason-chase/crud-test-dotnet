using Microsoft.EntityFrameworkCore;
using Mc2.CrudTest.Domain.Entities;

namespace Mc2.CrudTest.Infrastructure.Data;

/// <summary>
/// Entity Framework Core DbContext for the CRUD Test application.
/// Manages the database connection and entity configurations.
/// </summary>
public class CrudTestDbContext : DbContext
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CrudTestDbContext"/> class.
    /// </summary>
    /// <param name="options">The options to be used by a DbContext.</param>
    public CrudTestDbContext(DbContextOptions<CrudTestDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Gets or sets the Customers DbSet.
    /// </summary>
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Customer entity
        ConfigureCustomerEntity(modelBuilder);
    }

    private static void ConfigureCustomerEntity(ModelBuilder modelBuilder)
    {
        var customerBuilder = modelBuilder.Entity<Customer>();

        // Primary Key
        customerBuilder.HasKey(c => c.Id);

        // Properties
        customerBuilder.Property(c => c.Id)
            .ValueGeneratedNever();

        customerBuilder.Property(c => c.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        customerBuilder.Property(c => c.LastName)
            .IsRequired()
            .HasMaxLength(100);

        customerBuilder.Property(c => c.DateOfBirth)
            .IsRequired();

        customerBuilder.Property(c => c.PhoneNumber)
            .IsRequired()
            .HasMaxLength(20);  // Optimized for mobile number storage

        customerBuilder.Property(c => c.Email)
            .IsRequired()
            .HasMaxLength(255);

        customerBuilder.Property(c => c.BankAccountNumber)
            .IsRequired()
            .HasMaxLength(34);  // IBAN max length

        customerBuilder.Property(c => c.CreatedAt)
            .IsRequired()
            .HasDefaultValue(DateTime.UtcNow);

        customerBuilder.Property(c => c.UpdatedAt)
            .IsRequired(false);

        // Indexes for uniqueness and query performance
        customerBuilder.HasIndex(c => c.Email)
            .IsUnique()
            .HasName("IX_Customer_Email_Unique");

        customerBuilder.HasIndex(c => new { c.FirstName, c.LastName, c.DateOfBirth })
            .IsUnique()
            .HasName("IX_Customer_Uniqueness");

        // Table name
        customerBuilder.ToTable("Customers");
    }
}
