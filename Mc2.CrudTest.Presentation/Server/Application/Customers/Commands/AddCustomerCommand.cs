using Mc2.CrudTest.Presentation.Server.Application._BASE;
using Mc2.CrudTest.Presentation.Server.Application._BASE.Services;
using Mc2.CrudTest.Presentation.Server.Application.Customers.Routes.AddCustomer;
using Mc2.CrudTest.Presentation.Server.Domain.Customers.Entities;
using Mc2.CrudTest.Presentation.Server.Domain.Customers.Repositories;
using Mc2.CrudTest.Presentation.Server.Domain.Customers.ValueObjects;

namespace Mc2.CrudTest.Presentation.Server.Application.Customers.Commands;

public record AddCustomerCommand(AddCustomerInput Input) : ICommand<Customer>;

public class AddCustomerHandler(ICustomerRepository repository, IEncryptionService encryption) : ICommandHandler<AddCustomerCommand, Customer>
{

    public async Task<Customer> Handle(AddCustomerCommand request, CancellationToken cancellationToken)
    {
        var input = request.Input;
        var phoneNumber = PhoneNumber.FromRaw(input.PhoneNumber);
        var email = Email.FromRaw(input.Email);
        var dob = DateOfBirth.FromRaw(input.DateOfBirth);
        var iban = BankAccountNumber.FromRaw(input.BankAccountNumber);
        var customer = Customer.CreateRaw(input.FirstName, input.LastName, dob, phoneNumber, email, iban);

        var cipher = encryption.Encrypt(iban.Value);
        customer.EncryptBankAccount(cipher);

        await repository.AddAsync(customer, cancellationToken);

        return customer;
    }

}