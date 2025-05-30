using Mc2.CrudTest.Application.Customers.DTOs;
using MediatR;

namespace Mc2.CrudTest.Application.Customers.Queries.GetCustomerByEmail
{
    public record GetCustomerByEmailQuery(string Email) : IRequest<CustomerDto>;

}
