using Bank.DBContext;
using Bank.Domain.Customers;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Mc2.CrudTest.AcceptanceTests.UnitTest;

public class CustomerConfigurationTests
{
    private DbContextOptions<ApplicationDbContext> CreateSQLiteOptions()
    {
        return new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite("DataSource=:memory:")
            .Options;
    }

    private void EnsureDatabaseCreated(ApplicationDbContext context)
    {
        context.Database.OpenConnection();
        context.Database.EnsureCreated();
    }

    [Fact]
    public void Should_ThrowException_When_EmailIsNotUnique()
    {
        var options = CreateSQLiteOptions();

        using (var context = new ApplicationDbContext(options))
        {
            EnsureDatabaseCreated(context);

            var customer1 = Customer.create("John", "Doe", new DateTime(1980, 1, 1), "1234567890", "example@example.com", "123456");
            var customer2 = Customer.create("Jane", "Smith", new DateTime(1985, 2, 2), "0987654321", "example@example.com", "654321");

            context.Customers.Add(customer1);
            context.SaveChanges();

            context.Customers.Add(customer2);
            var exception = Assert.Throws<DbUpdateException>(() => context.SaveChanges());
            Assert.Contains("UNIQUE constraint failed", exception.InnerException.Message);
        }
    }

    //[Fact]
    //public void Should_ThrowException_When_PhoneNumberExceedsMaxLength()
    //{
    //    var options = CreateSQLiteOptions();

    //    using (var context = new ApplicationDbContext(options))
    //    {
    //        EnsureDatabaseCreated(context);

    //        var customer = Customer.create("John", "Doe", new DateTime(1980, 1, 1), "123456789001", "example@example.com", "123456");

    //        context.Customers.Add(customer);
    //        var exception = Assert.Throws<DbUpdateException>(() => context.SaveChanges());
    //        Assert.Contains("PhoneNumber", exception.InnerException.Message);
    //    }
    //}
}