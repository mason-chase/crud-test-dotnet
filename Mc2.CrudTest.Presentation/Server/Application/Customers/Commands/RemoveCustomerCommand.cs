using Mc2.CrudTest.Presentation.Server.Application._BASE;
using Mc2.CrudTest.Presentation.Server.Application._BASE.Extensions.Exceptions;
using Mc2.CrudTest.Presentation.Server.Application.Customers.Routes.RemoveCustomer;
using Mc2.CrudTest.Presentation.Server.Domain.Customers.Repositories;
using MediatR;

namespace Mc2.CrudTest.Presentation.Server.Application.Customers.Commands;

public record RemoveCustomerCommand(RemoveCustomerInput Input) : ICommand;

public class RemoveCustomerHandler(ICustomerRepository repository) : ICommandHandler<RemoveCustomerCommand>
{
    public async Task<Unit> Handle(RemoveCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await repository.FindByIdAsync(request.Input.Id, cancellationToken) ?? throw new NotFoundException($"Customer with Id {request.Input.Id} not found");
        await repository.RemoveAsync(customer, cancellationToken);

        return Unit.Value;
    }
}