using FluentValidation;
using MediatR;
using PhoneNumbers;

namespace Mc2.CrudTest.Application.Customers.Commands.CreateCustomer
{
    public record CreateCustomerCommand(string FirstName, string LastName, string Email, string PhoneNumber, string BankAccountNumber, DateTime DateOfBirth) : IRequest<Guid>;

    public class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
    {
        public CreateCustomerCommandValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty();
            RuleFor(x => x.LastName).NotEmpty();
            RuleFor(x => x.Email).EmailAddress();
            RuleFor(x => x.PhoneNumber).Must(BeValidIranianMobile).WithMessage("Invalid mobile number");
            RuleFor(x => x.BankAccountNumber).Must(BeValidIban).WithMessage("Invalid bank account number");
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

        private bool BeValidIban(string iban)
        {
            var validationResult = IbanNet.Iban.Validator.Validate(iban);
            return validationResult.IsValid &&
                   validationResult.Country.TwoLetterISORegionName == "IR" &&
                   iban.Length == 26; // Iranian IBANs are 26 characters long
        }
    }
}
