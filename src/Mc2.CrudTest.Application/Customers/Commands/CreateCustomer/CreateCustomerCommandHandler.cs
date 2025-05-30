using FluentValidation;
using Mc2.CrudTest.Application.Abstractions;
using Mc2.CrudTest.Domain.Customers;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Mc2.CrudTest.Application.Customers.Commands.CreateCustomer
{
    public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, Guid>
    {
        private readonly IApplicationDbContext _context;

        public CreateCustomerCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
        {
            if (await _context.Customers.AnyAsync(c => c.Email == request.Email, cancellationToken))
                throw new ValidationException("Email must be unique");

            if (await _context.Customers.AnyAsync(c => c.FirstName == request.FirstName &&
                                                       c.LastName == request.LastName &&
                                                       c.DateOfBirth == request.DateOfBirth,
                                                       cancellationToken))
                throw new ValidationException("Customer with this name and birth date already exists");

            var customer = new Customer
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                BankAccountNumber = request.BankAccountNumber,
                DateOfBirth = request.DateOfBirth
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync(cancellationToken);

            return customer.Id;
        }
    }
}
