using Mc2.CrudTest.Core.Application.DTOs;
using MediatR;

namespace Mc2.CrudTest.Core.Application
{
    public record GetAllCustomersQuery : IRequest<List<CustomerDto>>;
}
