using Mc2.CrudTest.Presentation.Server.Application.Commands;
using Mc2.CrudTest.Presentation.Shared.Kernel.Entities;
using Mc2.CrudTest.Presentation.Shared.Kernel.Repositories;
using Mc2.CrudTest.Presentation.Shared.Kernel.Results;
using Mc2.CrudTest.Presentation.Shared.Kernel.ValueObjects;
using System;
using System.Threading.Tasks;
using PhoneNumbers;

namespace Mc2.CrudTest.Presentation.Shared.Application.Handlers
{
    public class CreateCustomerHandler
    {
        private readonly ICustomerRepository _repo;

        public CreateCustomerHandler(ICustomerRepository repo)
        {
            _repo = repo;
        }

        public async Task<Result<Guid>> Handle(CreateCustomerCommand cmd)
        {
            PhoneNumber phone;
            try
            {
                var phoneNumberUtil = PhoneNumberUtil.GetInstance();
                //using france number +33 for simplicity
                //using libphonenumber-csharp as a port of Google LibPhoneNumber for c#
                var phoneNumber = phoneNumberUtil.Parse(cmd.PhoneNumber.ToString(), "FR");
                var isValid = phoneNumberUtil.IsValidNumber(phoneNumber);
                if (!isValid)
                {
                    throw new ArgumentException("invalid phone number");
                }
            }
            catch (ArgumentException ex)
            {
                return Result<Guid>.Fail(ex.Message);
            }

            if (!IsValidEmail(cmd.Email))
                return Result<Guid>.Fail("Invalid email format");

            if (string.IsNullOrWhiteSpace(cmd.BankAccountNumber))
                return Result<Guid>.Fail("Bank account number required");

            if (await _repo.ExistsByNameAndDobAsync(cmd.FirstName, cmd.LastName, cmd.DateOfBirth))
                return Result<Guid>.Fail("Customer already exists by FirstName+LastName+DOB");

            if (await _repo.ExistsByEmailAsync(cmd.Email))
                return Result<Guid>.Fail("Email already in use");

            var id = Guid.NewGuid();
            var customer = Customer.Create(id, cmd.FirstName, cmd.LastName, cmd.DateOfBirth, cmd.PhoneNumber, new Email(cmd.Email), new BankAccountNumber(cmd.BankAccountNumber));
            await _repo.AddAsync(customer);

            return Result<Guid>.Ok(id);
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
