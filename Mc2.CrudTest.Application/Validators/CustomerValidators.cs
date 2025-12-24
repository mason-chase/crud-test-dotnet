using FluentValidation;
using PhoneNumbers;
using Mc2.CrudTest.Application.DTOs;

namespace Mc2.CrudTest.Application.Validators;

/// <summary>
/// Validator for CreateCustomerDto using FluentValidation and Google LibPhoneNumber.
/// Validates all customer properties including email, phone number, and bank account.
/// </summary>
public class CreateCustomerDtoValidator : AbstractValidator<CreateCustomerDto>
{
	private static readonly PhoneNumberUtil PhoneNumberUtil = PhoneNumberUtil.GetInstance();

	public CreateCustomerDtoValidator()
	{
		RuleFor(x => x.FirstName)
		    .NotEmpty().WithMessage("First name is required.")
		    .MaximumLength(100).WithMessage("First name must not exceed 100 characters.");

		RuleFor(x => x.LastName)
		    .NotEmpty().WithMessage("Last name is required.")
		    .MaximumLength(100).WithMessage("Last name must not exceed 100 characters.");

		RuleFor(x => x.DateOfBirth)
		    .NotEmpty().WithMessage("Date of birth is required.")
		    .LessThan(DateTime.Today).WithMessage("Date of birth must be in the past.")
		    .GreaterThan(DateTime.Today.AddYears(-150)).WithMessage("Date of birth must be within reasonable range.");

		RuleFor(x => x.PhoneNumber)
		    .NotEmpty().WithMessage("Phone number is required.")
		    .Custom(ValidateMobileNumber);

		RuleFor(x => x.Email)
		    .NotEmpty().WithMessage("Email is required.")
		    .EmailAddress().WithMessage("Email must be a valid email address.")
		    .Custom(ValidateEmail)
		    .MaximumLength(255).WithMessage("Email must not exceed 255 characters.");

		RuleFor(x => x.BankAccountNumber)
		    .NotEmpty().WithMessage("Bank account number is required.")
		    .MaximumLength(34).WithMessage("Bank account number must not exceed 34 characters.")
		    .Custom(ValidateBankAccountNumber);
	}

	/// <summary>
	/// Validates that the email is a proper email format.
	/// </summary>
	private void ValidateEmail(string email, ValidationContext<CreateCustomerDto> context)
	{
		if (string.IsNullOrWhiteSpace(email))
		{
			return;
		}

		// Check if email contains @ and has proper format
		if (!email.Contains("@"))
		{
			context.AddFailure("Email", "Email must contain '@' symbol.");
			return;
		}

		var parts = email.Split('@');
		if (parts.Length != 2 || string.IsNullOrEmpty(parts[0]) || string.IsNullOrEmpty(parts[1]))
		{
			context.AddFailure("Email", "Email format is invalid.");
			return;
		}

		// Check if domain has at least one dot
		if (!parts[1].Contains("."))
		{
			context.AddFailure("Email", "Email domain must contain a dot.");
			return;
		}

		// Check domain parts
		var domainParts = parts[1].Split('.');
		if (domainParts.Any(p => string.IsNullOrEmpty(p)))
		{
			context.AddFailure("Email", "Email domain format is invalid.");
		}
	}

	/// <summary>
	/// Validates that the phone number is a valid mobile number using Google LibPhoneNumber.
	/// </summary>
	private void ValidateMobileNumber(string phoneNumber, ValidationContext<CreateCustomerDto> context)
	{
		if (string.IsNullOrWhiteSpace(phoneNumber))
		{
			return;
		}

		try
		{
			// Try to parse the phone number (assumes Iran country code if not provided)
			var parsedNumber = PhoneNumberUtil.Parse(phoneNumber, "IR");

			// Validate it's a mobile number (not landline)
			var numberType = PhoneNumberUtil.GetNumberType(parsedNumber);
			if (numberType != PhoneNumberType.MOBILE)
			{
				context.AddFailure("PhoneNumber", "Phone number must be a valid mobile number.");
			}

			// Validate the number is valid
			if (!PhoneNumberUtil.IsValidNumber(parsedNumber))
			{
				context.AddFailure("PhoneNumber", "Phone number is not valid.");
			}
		}
		catch (NumberParseException)
		{
			context.AddFailure("PhoneNumber", "Phone number format is invalid.");
		}
	}

	/// <summary>
	/// Validates the bank account number (basic IBAN validation).
	/// </summary>
	private static void ValidateBankAccountNumber(string bankAccountNumber, ValidationContext<CreateCustomerDto> context)
	{
		if (string.IsNullOrWhiteSpace(bankAccountNumber))
		{
			return;
		}

		// Basic IBAN validation (Iran IBAN starts with IR and is 26 characters)
		if (bankAccountNumber.Length < 15 || bankAccountNumber.Length > 34)
		{
			context.AddFailure("BankAccountNumber", "Bank account number length is invalid.");
			return;
		}

		// Check for IBAN format (letters followed by numbers)
		if (!char.IsLetter(bankAccountNumber[0]) || !char.IsLetter(bankAccountNumber[1]))
		{
			context.AddFailure("BankAccountNumber", "Bank account number must start with two letters (country code).");
		}
	}
}

/// <summary>
/// Validator for UpdateCustomerDto.
/// Extends CreateCustomerDtoValidator with additional ID validation.
/// </summary>
public class UpdateCustomerDtoValidator : AbstractValidator<UpdateCustomerDto>
{
	public UpdateCustomerDtoValidator()
	{
		RuleFor(x => x.Id)
		    .NotEmpty().WithMessage("Customer ID is required.");

		// Apply the same validation rules as CreateCustomerDto
		RuleFor(x => new CreateCustomerDto
		{
			FirstName = x.FirstName,
			LastName = x.LastName,
			DateOfBirth = x.DateOfBirth,
			PhoneNumber = x.PhoneNumber,
			Email = x.Email,
			BankAccountNumber = x.BankAccountNumber
		}).SetValidator(new CreateCustomerDtoValidator());
	}
}
