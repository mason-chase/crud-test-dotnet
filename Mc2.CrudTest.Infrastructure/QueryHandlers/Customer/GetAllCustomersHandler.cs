using Mc2.CrudTest.Core.Application;
using Mc2.CrudTest.Core.Application.DTOs;
using Mc2.CrudTest.Core.Domain.Entities;
using Mc2.CrudTest.Core.Domain.IRepositories;
using MediatR;

namespace Mc2.CrudTest.Core
{
    public class GetAllCustomersHandler : IRequestHandler<GetAllCustomersQuery, List<CustomerDto>>
    {
        private readonly IRepository<Customer> _repo;
        public GetAllCustomersHandler(IRepository<Customer> repo) => _repo = repo;

        public async Task<List<CustomerDto>> Handle(GetAllCustomersQuery request, CancellationToken cancellationToken)
        {
            var customers = await _repo.GetAllAsync();
            return customers.Select(c => new CustomerDto(c.Id, c.FirstName, c.LastName, c.DateOfBirth, c.PhoneNumber, c.Email, c.BankAccountNumber)).ToList();
        }
    }
}
