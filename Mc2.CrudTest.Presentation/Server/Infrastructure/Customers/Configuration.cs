using Mc2.CrudTest.Presentation.Server.Domain.Customers.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mc2.CrudTest.Presentation.Server.Infrastructure.Customers;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> b)
    {
        b.ToTable("customers");

        b.Ignore(c => c.FullName);

        b.Property(b => b.Email)
            .HasColumnName("email")
            .HasColumnOrder(1)
            .IsRequired()
            .HasMaxLength(100)
            .HasConversion(CustomerConversion.EmailConverter);

        b.Property(b => b.FirstName)
            .HasColumnName("first_name")
            .HasColumnOrder(2)
            .IsRequired()
            .HasMaxLength(50);

        b.Property(b => b.LastName)
            .HasColumnName("last_name")
            .HasColumnOrder(3)
            .IsRequired()
            .HasMaxLength(50);

        b.Property(p => p.PhoneNumber)
                .HasColumnName("phone_number")
                .HasColumnOrder(4)
                .HasMaxLength(32)
                .HasConversion(CustomerConversion.PhoneNumberNumberConverter)
                .IsRequired();


        b.Property(b => b.DateOfBirth)
            .HasColumnName("date_of_birth")
            .HasColumnOrder(6)
            .IsRequired()
            .HasConversion(CustomerConversion.DateOfBirthConverter)
            .HasColumnType("date");

        b.Property(b => b.BankAccountNumber)
            .HasColumnName("bank_account_number")
            .HasColumnOrder(7)
            .IsRequired()
            .HasMaxLength(100)
            .HasConversion(CustomerConversion.BankAccountNumberConverter);

        b.HasIndex(c => c.Email).IsUnique();
        b.HasIndex(c => new { c.FirstName, c.LastName, c.DateOfBirth }).IsUnique();
    }
}
