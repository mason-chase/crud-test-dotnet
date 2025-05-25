using Mc2.CrudTest.Presentation.Server.Application._BASE;
using Mc2.CrudTest.Presentation.Server.Application._BASE.Extensions.Exceptions;
using Mc2.CrudTest.Presentation.Server.Application._BASE.Services;
using Mc2.CrudTest.Presentation.Server.Application.Customers.Routes.UpdateCustomer;
using Mc2.CrudTest.Presentation.Server.Application.Customers.Services;
using Mc2.CrudTest.Presentation.Server.Domain.Customers.Repositories;
using MediatR;

namespace Mc2.CrudTest.Presentation.Server.Application.Customers.Commands;

public record UpdateCustomerCommand(int Id, UpdateCustomerInput Input) : ICommand;

public class UpdateCustomerHandler(ICustomerRepository repository, IEncryptionService encryption) : ICommandHandler<UpdateCustomerCommand>
{
    public async Task<Unit> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await repository.FindByIdAsync(request.Id, cancellationToken) ?? throw new NotFoundException("Customer not found");
        var input = request.Input;

        new CustomerUpdater(customer, encryption)
            .UpdateFirstNameIfProvided(input.FirstName)
            .UpdateLastNameIfProvided(input.LastName)
            .UpdatePhoneNumberIfProvided(input.PhoneNumber)
            .UpdateEmailIfProvided(input.Email)
            .UpdateDateOfBirthIfProvided(input.DateOfBirth)
            .UpdateBankAccountIfProvided(input.BankAccountNumber);

        await repository.UpdateAsync(customer, cancellationToken);

        return Unit.Value;
    }
}