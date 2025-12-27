using Mc2.CrudTest.Core.Application;
using Mc2.CrudTest.Core.Application.DTOs;
using Mc2.CrudTest.Core.Application.Queries.Customer.Mc2.CrudTest.Core.Application.Queries;
using Mc2.CrudTest.Core.Domain.Entities;
using Mc2.CrudTest.Core.Domain.Exceptions;
using Mc2.CrudTest.Core.Domain.IRepositories;
using MediatR;

namespace Mc2.CrudTest.Core
{
    public class GetCustomerByIdHandler : IRequestHandler<GetCustomerByIdQuery, CustomerDto>
    {
        private readonly IRepository<Customer> _repo;
        public GetCustomerByIdHandler(IRepository<Customer> repo) => _repo = repo;

        public async Task<CustomerDto> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
        {
            var customer = await _repo.GetByIdAsync(request.Id);
            return new CustomerDto(customer.Id, customer.FirstName, customer.LastName, customer.DateOfBirth, customer.PhoneNumber, customer.Email, customer.BankAccountNumber);
        }
    }
}
