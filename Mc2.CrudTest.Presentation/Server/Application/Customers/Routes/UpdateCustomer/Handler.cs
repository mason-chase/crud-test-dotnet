using Mc2.CrudTest.Presentation.Server.Application.Customers.Commands;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Mc2.CrudTest.Presentation.Server.Application.Customers.Routes.UpdateCustomer;

public record UpdateCustomerInput(
    string? FirstName,
    string? LastName,
    DateOnly? DateOfBirth,
    string? PhoneNumber,
    string? Email,
    string? BankAccountNumber
);

public class UpdateCustomerHandler
{
    public static async Task<Results<BadRequest, UnprocessableEntity, NoContent>> Handle(UpdateCustomerInput input, [FromRoute] int id, ISender sender, CancellationToken cancellationToken)
    {
        var command = new UpdateCustomerCommand(id, input);
        await sender.Send(command, cancellationToken);
        return TypedResults.NoContent();
    }
}