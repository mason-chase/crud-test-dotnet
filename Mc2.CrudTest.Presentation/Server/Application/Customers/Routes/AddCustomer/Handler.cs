using Mc2.CrudTest.Presentation.Server.Application.Customers.Commands;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
namespace Mc2.CrudTest.Presentation.Server.Application.Customers.Routes.AddCustomer;

public record AddCustomerInput(
    string FirstName,
    string LastName,
    DateOnly DateOfBirth,
    string PhoneNumber,
    string Email,
    string BankAccountNumber
);

public record AddCustomerOutput(int Id);

public class AddCustomerHandler
{
    public static async Task<Results<BadRequest, UnprocessableEntity, Created>> Handle(AddCustomerInput input, ISender sender, CancellationToken cancellationToken)
    {
        var command = new AddCustomerCommand(input);
        await sender.Send(command, cancellationToken);

        return TypedResults.Created();
    }
}