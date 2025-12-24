using FluentAssertions;
using Mc2.CrudTest.Domain.Entities;
using Mc2.CrudTest.Domain.Exceptions;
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
			var customer = Customer.Create(firstName, lastName, dateOfBirth, phoneNumber, email, bankAccountNumber);

			// Assert
			customer.FirstName.Should().Be(firstName);
			customer.LastName.Should().Be(lastName);
			customer.DateOfBirth.Should().Be(dateOfBirth);
			customer.PhoneNumber.Should().Be(phoneNumber);
			customer.Email.Should().Be(email);
			customer.BankAccountNumber.Should().Be(bankAccountNumber);
		}

		[Test]
		public void Create_WithNullFirstName_ShouldThrowException()
		{
			// Arrange & Act & Assert
			Assert.Throws<ArgumentException>(() => Customer.Create(null!, "Doe", DateTime.Now.AddYears(-30), "+989123456789", "john@example.com", "DE89370400440532013000"));
		}

		[Test]
		public void Create_WithNullLastName_ShouldThrowException()
		{
			// Arrange & Act & Assert
			Assert.Throws<ArgumentException>(() => Customer.Create("John", null!, DateTime.Now.AddYears(-30), "+989123456789", "john@example.com", "DE89370400440532013000"));
		}

		[Test]
		public void Update_ValidCustomer_ShouldUpdateSuccessfully()
		{
			// Arrange
			var customer = Customer.Create("John", "Doe", new DateTime(1990, 1, 1), "+989123456789", "john@example.com", "DE89370400440532013000");
			var newFirstName = "Jane";
			var newLastName = "Smith";
			var newEmail = "jane.smith@example.com";

			// Act
			customer.Update(newFirstName, newLastName, newEmail, "+989987654321", "DE89370400440532013000");

			// Assert
			customer.FirstName.Should().Be(newFirstName);
			customer.LastName.Should().Be(newLastName);
			customer.Email.Should().Be(newEmail);
		}

		[Test]
		public void Update_WithNullFirstName_ShouldThrowException()
		{
			// Arrange
			var customer = Customer.Create("John", "Doe", new DateTime(1990, 1, 1), "+989123456789", "john@example.com", "DE89370400440532013000");

			// Act & Assert
			Assert.Throws<ArgumentException>(() => customer.Update(null!, "Smith", "jane@example.com", "+989987654321", "DE89370400440532013000"));
		}
	}
}
