using MediatR;

namespace Mc2.CrudTest.Core.Application.Commands
{
    public record CreateCustomerCommand(
        string FirstName
        , string LastName
        , DateTime DateOfBirth
        , string PhoneNumber
        , string Email
        , string BankAccountNumber) 
        : IRequest<Guid>;
}
