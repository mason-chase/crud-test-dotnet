using Mc2.CrudTest.Application.Customers.DTOs;
using MediatR;

namespace Mc2.CrudTest.Application.Customers.Queries.GetAllCustomers
{
    public record GetAllCustomersQuery : IRequest<List<CustomerDto>>;
}
