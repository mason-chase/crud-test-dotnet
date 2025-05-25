using FluentValidation;
using Mc2.CrudTest.Presentation.Server.Application._BASE.Extensions.Validators;


namespace Mc2.CrudTest.Presentation.Server.Application.Customers.Routes.AddCustomer;

public class AddCustomerInputValidator : AbstractValidator<AddCustomerInput>
{
    public AddCustomerInputValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().MinimumLength(2).MaximumLength(50);
        RuleFor(x => x.LastName)
            .NotEmpty().MinimumLength(2).MaximumLength(50);
        RuleFor(x => x.DateOfBirth)
            .NotEmpty();
        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .PhoneNumber();
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();
        RuleFor(x => x.BankAccountNumber)
            .NotEmpty()
            .IBan();
    }
}