using FluentValidation;
using Mc2.CrudTest.Presentation.Server.Application._BASE.Extensions.Validators;

namespace Mc2.CrudTest.Presentation.Server.Application.Customers.Routes.UpdateCustomer;

public class UpdateCustomerInputValidator : AbstractValidator<UpdateCustomerInput>
{
    public UpdateCustomerInputValidator()
    {
        RuleFor(x => x.FirstName)
            .MinimumLength(2).MaximumLength(50)
            .When(x => x.FirstName != null);
        RuleFor(x => x.LastName)
            .MinimumLength(2).MaximumLength(50)
            .When(x => x.LastName != null);
        RuleFor(x => x.DateOfBirth)
            .NotEmpty()
            .When(x => x.DateOfBirth != null);
        RuleFor(x => x.PhoneNumber)
            .PhoneNumber()
            .When(x => x.PhoneNumber != null);
        RuleFor(x => x.Email)
            .EmailAddress()
            .When(x => x.Email != null);
        RuleFor(x => x.BankAccountNumber)
            .IBan()
            .When(x => x.BankAccountNumber != null);
    }
}