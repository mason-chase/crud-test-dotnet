using Mc2.CrudTest.Application.Abstractions;
using Mc2.CrudTest.Application.Customers.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Mc2.CrudTest.Application.Customers.Queries.GetCustomerByEmail
{
    public class GetCustomerByEmailQueryHandler : IRequestHandler<GetCustomerByEmailQuery, CustomerDto?>
    {
        private readonly IApplicationDbContext _context;

        public GetCustomerByEmailQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<CustomerDto?> Handle(GetCustomerByEmailQuery request, CancellationToken cancellationToken)
        {
            var customer = await _context.Customers
                .Where(c => c.Email.ToLower() == request.Email.ToLower())
                .FirstOrDefaultAsync(cancellationToken);

            if (customer == null) return null;

            return new CustomerDto
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,
                DateOfBirth = customer.DateOfBirth,
                BankAccountNumber = customer.BankAccountNumber
            };
        }
    }

}
