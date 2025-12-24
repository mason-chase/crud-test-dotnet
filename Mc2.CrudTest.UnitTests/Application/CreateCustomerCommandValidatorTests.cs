using FluentAssertions;
using Mc2.CrudTest.Application.DTOs;
using Mc2.CrudTest.Application.Validators;
using NUnit.Framework;
using System;

namespace Mc2.CrudTest.UnitTests.Application
{
	[TestFixture]
	public class CreateCustomerDtoValidatorTests
	{
		private CreateCustomerDtoValidator _validator = null!;

		[SetUp]
		public void Setup()
		{
			_validator = new CreateCustomerDtoValidator();
		}

		[Test]
		public void Validate_ValidDto_ShouldPass()
		{
			// Arrange
			var dto = new CreateCustomerDto
			{
				FirstName = "John",
				LastName = "Doe",
				DateOfBirth = new DateTime(1990, 1, 1),
				PhoneNumber = "+989123456789",
				Email = "john.doe@example.com",
				BankAccountNumber = "DE89370400440532013000"
			};

			// Act
			var result = _validator.Validate(dto);

			// Assert
			result.IsValid.Should().BeTrue();
		}

		[Test]
		public void Validate_MissingFirstName_ShouldFail()
		{
			// Arrange
			var dto = new CreateCustomerDto
			{
				FirstName = "",
				LastName = "Doe",
				DateOfBirth = new DateTime(1990, 1, 1),
				PhoneNumber = "+989123456789",
				Email = "john.doe@example.com",
				BankAccountNumber = "DE89370400440532013000"
			};

			// Act
			var result = _validator.Validate(dto);

			// Assert
			result.IsValid.Should().BeFalse();
			result.Errors.Should().Contain(x => x.PropertyName == "FirstName");
		}

		[Test]
		public void Validate_MissingLastName_ShouldFail()
		{
			// Arrange
			var dto = new CreateCustomerDto
			{
				FirstName = "John",
				LastName = "",
				DateOfBirth = new DateTime(1990, 1, 1),
				PhoneNumber = "+989123456789",
				Email = "john.doe@example.com",
				BankAccountNumber = "DE89370400440532013000"
			};

			// Act
			var result = _validator.Validate(dto);

			// Assert
			result.IsValid.Should().BeFalse();
			result.Errors.Should().Contain(x => x.PropertyName == "LastName");
		}

		[Test]
		public void Validate_InvalidEmail_ShouldFail()
		{
			// Arrange
			var dto = new CreateCustomerDto
			{
				FirstName = "John",
				LastName = "Doe",
				DateOfBirth = new DateTime(1990, 1, 1),
				PhoneNumber = "+989123456789",
				Email = "invalid-email",
				BankAccountNumber = "DE89370400440532013000"
			};

			// Act
			var result = _validator.Validate(dto);

			// Assert
			result.IsValid.Should().BeFalse();
			result.Errors.Should().Contain(x => x.PropertyName == "Email");
		}

		[Test]
		public void Validate_InvalidIban_ShouldFail()
		{
			// Arrange
			var dto = new CreateCustomerDto
			{
				FirstName = "John",
				LastName = "Doe",
				DateOfBirth = new DateTime(1990, 1, 1),
				PhoneNumber = "+989123456789",
				Email = "john.doe@example.com",
				BankAccountNumber = "INVALID-IBAN"
			};

			// Act
			var result = _validator.Validate(dto);

			// Assert
			result.IsValid.Should().BeFalse();
			result.Errors.Should().Contain(x => x.PropertyName == "BankAccountNumber");
		}

		[Test]
		public void Validate_FutureDateOfBirth_ShouldFail()
		{
			// Arrange
			var dto = new CreateCustomerDto
			{
				FirstName = "John",
				LastName = "Doe",
				DateOfBirth = DateTime.Today.AddYears(1),
				PhoneNumber = "+989123456789",
				Email = "john.doe@example.com",
				BankAccountNumber = "DE89370400440532013000"
			};

			// Act
			var result = _validator.Validate(dto);

			// Assert
			result.IsValid.Should().BeFalse();
			result.Errors.Should().Contain(x => x.PropertyName == "DateOfBirth");
		}

		[Test]
		public void Validate_MissingPhoneNumber_ShouldFail()
		{
			// Arrange
			var dto = new CreateCustomerDto
			{
				FirstName = "John",
				LastName = "Doe",
				DateOfBirth = new DateTime(1990, 1, 1),
				PhoneNumber = "",
				Email = "john.doe@example.com",
				BankAccountNumber = "DE89370400440532013000"
			};

			// Act
			var result = _validator.Validate(dto);

			// Assert
			result.IsValid.Should().BeFalse();
			result.Errors.Should().Contain(x => x.PropertyName == "PhoneNumber");
		}

		[Test]
		public void Validate_MissingBankAccountNumber_ShouldFail()
		{
			// Arrange
			var dto = new CreateCustomerDto
			{
				FirstName = "John",
				LastName = "Doe",
				DateOfBirth = new DateTime(1990, 1, 1),
				PhoneNumber = "+989123456789",
				Email = "john.doe@example.com",
				BankAccountNumber = ""
			};

			// Act
			var result = _validator.Validate(dto);

			// Assert
			result.IsValid.Should().BeFalse();
			result.Errors.Should().Contain(x => x.PropertyName == "BankAccountNumber");
		}
	}
}
