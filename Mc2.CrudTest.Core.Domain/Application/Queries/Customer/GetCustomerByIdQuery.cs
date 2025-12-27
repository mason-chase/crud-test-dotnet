using Mc2.CrudTest.Core.Application.DTOs;
using MediatR;

namespace Mc2.CrudTest.Core.Application.Queries.Customer
{
    namespace Mc2.CrudTest.Core.Application.Queries
    {
        public record GetCustomerByIdQuery(Guid Id) : IRequest<CustomerDto>;
    }
}
