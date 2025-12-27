using Mc2.CrudTest.Core.Application.Commands;
using Mc2.CrudTest.Core.Domain.Entities;
using Mc2.CrudTest.Core.Domain.Exceptions;
using Mc2.CrudTest.Core.Domain.IRepositories;
using Mc2.CrudTest.Infrastructure.DbContext;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PhoneNumbers;
using System.Text.RegularExpressions;
using AppDbContext = Mc2.CrudTest.AppDbContext;

namespace Mc2.CrudTest.Infrastructure.CommandHandlers
{
    public class UpdateCustomerHandler : IRequestHandler<UpdateCustomerCommand>
    {
        private readonly IRepository<Customer> _repo;
        private readonly IEventStore _eventStore;
        private readonly AppDbContext _context;

        public UpdateCustomerHandler(IRepository<Customer> repo, IEventStore eventStore, AppDbContext context)
        {
            _repo = repo;
            _eventStore = eventStore;
            _context = context;
        }

        public async Task Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
        {
            var customer = await _repo.GetByIdAsync(request.Id);

            // Validate mobile phone using Google LibPhoneNumber
            var phoneUtil = PhoneNumberUtil.GetInstance();
            try
            {
                var phoneNumber = phoneUtil.Parse(request.PhoneNumber, null);
                if (!phoneUtil.IsValidNumber(phoneNumber) || phoneUtil.GetNumberType(phoneNumber) != PhoneNumberType.MOBILE)
                    throw new ValidationException("Must be a valid mobile number");
            }
            catch (NumberParseException)
            {
                throw new ValidationException("Must be a valid mobile number");
            }

            // Validate email
            if (!Regex.IsMatch(request.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ValidationException("Invalid email format");

            // Validate bank account
            if (string.IsNullOrWhiteSpace(request.BankAccountNumber))
                throw new ValidationException("Bank account number is required");

            // Normalize DateOfBirth
            var normalizedDob = DateTime.SpecifyKind(request.DateOfBirth.Date, DateTimeKind.Utc);
            var startOfDay = normalizedDob.Date;
            var endOfDay = startOfDay.AddDays(1);

            var existingCustomer = await _repo.AnyAsync(c => 
                c.FirstName == request.FirstName &&
                c.LastName == request.LastName &&
                c.DateOfBirth >= startOfDay && c.DateOfBirth < endOfDay &&
                c.Id != request.Id);
            
            if (existingCustomer)
                throw new DuplicateCustomerException("A customer with the same first name, last name, and date of birth already exists");

            if (await _repo.AnyAsync(c => c.Email == request.Email && c.Id != request.Id))
                throw new DuplicateCustomerException("A customer with this email already exists");

            customer.Update(request.FirstName, request.LastName, normalizedDob,
                            request.PhoneNumber, request.Email, request.BankAccountNumber);

            await _repo.UpdateAsync(customer);
            
            try
            {
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("unique constraint") == true || 
                                               ex.InnerException?.Message.Contains("duplicate key") == true)
            {
                throw new DuplicateCustomerException("A customer with the same first name, last name, and date of birth already exists");
            }
            
            await _eventStore.SaveEventsAsync(customer.Events);
        }
    }
}