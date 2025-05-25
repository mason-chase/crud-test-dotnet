using Mc2.CrudTest.Presentation.Server.Application._BASE;
using Mc2.CrudTest.Presentation.Server.Domain.Customers.Entities;
using Mc2.CrudTest.Presentation.Server.Domain.Customers.Repositories;

namespace Mc2.CrudTest.Presentation.Server.Application.Customers.Queries;

public record ListCustomersQuery()
    : IQuery<IEnumerable<Customer>>;

public class ListCustomersQueryHandler(ICustomerRepository repository) : IQueryHandler<ListCustomersQuery, IEnumerable<Customer>>
{
    public async Task<IEnumerable<Customer>> Handle(ListCustomersQuery request, CancellationToken cancellationToken)
    {
        var customers = await repository.ListAsync(cancellationToken);
        return customers;
    }
}