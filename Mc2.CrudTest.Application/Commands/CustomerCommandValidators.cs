using FluentValidation;
using Mc2.CrudTest.Application.DTOs;
using Mc2.CrudTest.Application.Validators;

namespace Mc2.CrudTest.Application.Commands;

/// <summary>
/// Validator for CreateCustomerCommand.
/// Uses the CreateCustomerDtoValidator internally.
/// </summary>
public class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
{
	public CreateCustomerCommandValidator(CreateCustomerDtoValidator dtoValidator)
	{
		RuleFor(x => x.Dto)
		    .SetValidator(dtoValidator);
	}
}

/// <summary>
/// Validator for UpdateCustomerCommand.
/// Uses the UpdateCustomerDtoValidator internally.
/// </summary>
public class UpdateCustomerCommandValidator : AbstractValidator<UpdateCustomerCommand>
{
	public UpdateCustomerCommandValidator(UpdateCustomerDtoValidator dtoValidator)
	{
		RuleFor(x => x.Dto)
		    .SetValidator(dtoValidator);
	}
}
