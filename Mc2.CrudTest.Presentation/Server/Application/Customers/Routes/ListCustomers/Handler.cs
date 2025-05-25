using Mc2.CrudTest.Presentation.Server.Application.Customers.Queries;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Mc2.CrudTest.Presentation.Server.Application.Customers.Routes.ListCustomers;

public record ListCustomersOutput(
    int Id,
    string FullName,
    int Age,
    string PhoneNumber,
    string Email
);

public class ListCustomersHandler
{
    public static async Task<Ok<IEnumerable<ListCustomersOutput>>> Handle(ISender sender, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new ListCustomersQuery(), cancellationToken);
        var output = result.Select(c => new ListCustomersOutput(
                c.Id,
                c.FullName,
                c.DateOfBirth.Age,
                c.PhoneNumber.ToString(),
                c.Email.ToString()
            ));

        return TypedResults.Ok(output);
    }
}