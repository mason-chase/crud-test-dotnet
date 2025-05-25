using Mc2.CrudTest.Presentation.Server.Application.Customers.Commands;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Mc2.CrudTest.Presentation.Server.Application.Customers.Routes.RemoveCustomer;

public record RemoveCustomerInput(int Id);

public class RemoveCustomerHandler
{
    public static async Task<Results<NotFound, NoContent>> Handle([FromRoute] int id, ISender sender, CancellationToken cancellationToken)
    {
        var command = new RemoveCustomerCommand(new RemoveCustomerInput(id));
        await sender.Send(command, cancellationToken);
        return TypedResults.NoContent();
    }
}