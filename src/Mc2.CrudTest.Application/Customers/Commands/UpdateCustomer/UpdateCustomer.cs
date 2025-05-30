using FluentValidation;
using MediatR;
using PhoneNumbers;

namespace Mc2.CrudTest.Application.Customers.Commands.UpdateCustomer
{
    public record UpdateCustomerCommand(Guid Id, string FirstName, string LastName, string Email, string PhoneNumber, string BankAccountNumber, DateTime DateOfBirth) : IRequest;

    public class UpdateCustomerCommandValidator : AbstractValidator<UpdateCustomerCommand>
    {
        public UpdateCustomerCommandValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty();
            RuleFor(x => x.LastName).NotEmpty();
            RuleFor(x => x.Email).EmailAddress();
            RuleFor(x => x.PhoneNumber).Must(BeValidIranianMobile).WithMessage("Invalid mobile number");
            RuleFor(x => x.BankAccountNumber).Must(IsValidIranIban).WithMessage("Invalid bank account number");
        }

        private bool BeValidIranianMobile(string phone)
        {
            var phoneUtil = PhoneNumberUtil.GetInstance();
            try
            {
                var number = phoneUtil.Parse(phone, "IR");
                return phoneUtil.IsValidNumberForRegion(number, "IR") &&
                       phone.StartsWith("+989");
            }
            catch { return false; }
        }

        public static bool IsValidIranIban(string iban)
        {
            if (string.IsNullOrWhiteSpace(iban))
                return false;

            iban = iban.Replace(" ", "").ToUpperInvariant();

            if (iban.Length != 26)
                return false;

            if (!iban.StartsWith("IR"))
                return false;

            var bbanPart = iban.Substring(2);
            if (!System.Text.RegularExpressions.Regex.IsMatch(bbanPart, @"^[0-9A-Z]{24}$"))
                return false;

            return true;
        }
    }
}
