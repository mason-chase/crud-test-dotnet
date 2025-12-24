using FluentAssertions;
using Mc2.CrudTest.Infrastructure.Data;
using NUnit.Framework;
using System;

namespace Mc2.CrudTest.UnitTests.Infrastructure
{
	[TestFixture]
	public class CrudTestDbContextTests
	{
		[Test]
		public void DbContext_Configuration_ShouldBeValid()
		{
			// Arrange & Act
			var optionsBuilder = new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<CrudTestDbContext>();
			optionsBuilder.UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString());

			// Assert
			var context = new CrudTestDbContext(optionsBuilder.Options);
			context.Should().NotBeNull();
			context.Customers.Should().NotBeNull();
		}
	}
}
