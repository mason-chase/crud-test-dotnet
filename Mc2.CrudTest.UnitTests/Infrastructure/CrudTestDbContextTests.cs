using FluentAssertions;
using Mc2.CrudTest.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System;
using System.Threading.Tasks;
using System.Linq;
using Mc2.CrudTest.Domain.Entities;

namespace Mc2.CrudTest.UnitTests.Infrastructure
{
	[TestFixture]
	public class CrudTestDbContextTests
	{
		private DbContextOptions<CrudTestDbContext> _options = null!;

		[SetUp]
		public void Setup()
		{
			_options = new DbContextOptionsBuilder<CrudTestDbContext>()
				.UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
				.Options;
		}

		[Test]
		public void DbContext_Initialization_ShouldBeSuccessful()
		{
			// Arrange & Act
			var context = new CrudTestDbContext(_options);

			// Assert
			context.Should().NotBeNull();
			context.Customers.Should().NotBeNull();
		}

		[Test]
		public async Task DbContext_CanAddCustomer_Successfully()
		{
			// Arrange
			var customer = Customer.Create(
				"John",
				"Doe",
				new DateTime(1990, 1, 1),
				"+989123456789",
				"john@example.com",
				"DE89370400440532013000");

			// Act
			using (var context = new CrudTestDbContext(_options))
			{
				context.Customers.Add(customer);
				var result = await context.SaveChangesAsync();

				// Assert
				result.Should().Be(1);
			}

			// Verify
			using (var context = new CrudTestDbContext(_options))
			{
				var savedCustomer = await context.Customers.FindAsync(customer.Id);
				savedCustomer.Should().NotBeNull();
				savedCustomer!.Email.Should().Be("john@example.com");
			}
		}

		[Test]
		public async Task DbContext_CanQueryCustomers_Successfully()
		{
			// Arrange
			var customer1 = Customer.Create(
				"John",
				"Doe",
				new DateTime(1990, 1, 1),
				"+989123456789",
				"john@example.com",
				"DE89370400440532013000");

			var customer2 = Customer.Create(
				"Jane",
				"Smith",
				new DateTime(1985, 5, 15),
				"+989987654321",
				"jane@example.com",
				"DE89370400440532013001");

			// Act
			using (var context = new CrudTestDbContext(_options))
			{
				context.Customers.AddRange(customer1, customer2);
				await context.SaveChangesAsync();
			}

			// Assert
			using (var context = new CrudTestDbContext(_options))
			{
				var allCustomers = context.Customers.ToList();
				allCustomers.Should().HaveCount(2);
			}
		}
	}
}
