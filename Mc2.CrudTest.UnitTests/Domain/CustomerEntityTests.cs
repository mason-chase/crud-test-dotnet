using FluentAssertions;
using Mc2.CrudTest.Domain.Entities;
using NUnit.Framework;
using System;

namespace Mc2.CrudTest.UnitTests.Domain
{
	[TestFixture]
	public class CustomerEntityTests
	{
		[Test]
		public void Create_ValidCustomer_ShouldCreateSuccessfully()
		{
			// Arrange
			var firstName = "John";
			var lastName = "Doe";
			var dateOfBirth = new DateTime(1990, 1, 1);
			var phoneNumber = "+989123456789";
			var email = "john.doe@example.com";
			var bankAccountNumber = "DE89370400440532013000";

			// Act
			var customer = Customer.Create(
				firstName,
				lastName,
				dateOfBirth,
				phoneNumber,
				email,
				bankAccountNumber);

			// Assert
			customer.Should().NotBeNull();
			customer.FirstName.Should().Be(firstName);
			customer.LastName.Should().Be(lastName);
			customer.DateOfBirth.Should().Be(dateOfBirth);
			customer.PhoneNumber.Should().Be(phoneNumber);
			customer.Email.Should().Be(email);
			customer.BankAccountNumber.Should().Be(bankAccountNumber);
			customer.Id.Should().NotBeEmpty();
			customer.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
		}

		[Test]
		public void Create_ValidCustomer_ShouldHaveAuditFields()
		{
			// Arrange & Act
			var customer = Customer.Create(
				"Jane",
				"Smith",
				new DateTime(1985, 5, 15),
				"+989987654321",
				"jane.smith@example.com",
				"DE89370400440532013001");

			// Assert
			customer.Id.Should().NotBeEmpty();
			customer.CreatedAt.Should().NotBe(default(DateTime));
			customer.UpdatedAt.Should().BeNull();
		}

		[Test]
		public void Update_ValidCustomer_ShouldUpdateProperties()
		{
			// Arrange
			var customer = Customer.Create(
				"John",
				"Doe",
				new DateTime(1990, 1, 1),
				"+989123456789",
				"john@example.com",
				"DE89370400440532013000");

			var newFirstName = "Jane";
			var newLastName = "Smith";
			var newDateOfBirth = new DateTime(1985, 5, 15);
			var newPhoneNumber = "+989987654321";
			var newEmail = "jane.smith@example.com";
			var newBankAccount = "DE89370400440532013001";

			// Act
			customer.Update(
				newFirstName,
				newLastName,
				newDateOfBirth,
				newPhoneNumber,
				newEmail,
				newBankAccount);

			// Assert
			customer.FirstName.Should().Be(newFirstName);
			customer.LastName.Should().Be(newLastName);
			customer.DateOfBirth.Should().Be(newDateOfBirth);
			customer.Email.Should().Be(newEmail);
			customer.PhoneNumber.Should().Be(newPhoneNumber);
			customer.BankAccountNumber.Should().Be(newBankAccount);
			customer.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
		}

		[Test]
		public void Update_ShouldSetUpdatedAtTimestamp()
		{
			// Arrange
			var customer = Customer.Create(
				"John",
				"Doe",
				new DateTime(1990, 1, 1),
				"+989123456789",
				"john@example.com",
				"DE89370400440532013000");

			var initialUpdatedAt = customer.UpdatedAt;

			// Act
			customer.Update(
				"Jane",
				"Smith",
				new DateTime(1985, 5, 15),
				"+989987654321",
				"jane@example.com",
				"DE89370400440532013001");

			// Assert
			customer.UpdatedAt.Should().NotBeNull();
			customer.UpdatedAt.Should().BeAfter(customer.CreatedAt);
		}

		[Test]
		public void Create_DifferentCustomers_ShouldHaveDifferentIds()
		{
			// Act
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

			// Assert
			customer1.Id.Should().NotBe(customer2.Id);
		}
	}
}
