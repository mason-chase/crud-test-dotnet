using MediatR;

namespace Mc2.CrudTest.Core.Application.Commands
{
    public record DeleteCustomerCommand(Guid Id)
        : IRequest;
}
