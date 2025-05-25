using Mc2.CrudTest.Presentation.Server.Application._BASE.Services;
using Mc2.CrudTest.Presentation.Server.Domain.Customers.Entities;

namespace Mc2.CrudTest.Presentation.Server.Application.Customers.Services;

public class CustomerUpdater
{
    private readonly Customer _customer;
    private readonly IEncryptionService _encryption;

    public CustomerUpdater(Customer customer, IEncryptionService encryption)
    {
        _customer = customer;
        _encryption = encryption;
    }

    public CustomerUpdater UpdateFirstNameIfProvided(string? firstName)
    {
        if (!string.IsNullOrEmpty(firstName))
            _customer.UpdateFirstName(firstName);
        return this;
    }

    public CustomerUpdater UpdateLastNameIfProvided(string? lastName)
    {
        if (!string.IsNullOrEmpty(lastName))
            _customer.UpdateLastName(lastName);
        return this;
    }

    public CustomerUpdater UpdatePhoneNumberIfProvided(string? phoneNumber)
    {
        if (!string.IsNullOrEmpty(phoneNumber))
            _customer.UpdatePhoneNumber(phoneNumber);
        return this;
    }

    public CustomerUpdater UpdateEmailIfProvided(string? email)
    {
        if (!string.IsNullOrEmpty(email))
            _customer.UpdateEmail(email);
        return this;
    }

    public CustomerUpdater UpdateDateOfBirthIfProvided(DateOnly? dateOfBirth)
    {
        if (dateOfBirth.HasValue)
            _customer.UpdateDateOfBirth(dateOfBirth.Value);
        return this;
    }

    public CustomerUpdater UpdateBankAccountIfProvided(string? bankAccount)
    {
        if (!string.IsNullOrEmpty(bankAccount))
        {
            var cipher = _encryption.Encrypt(bankAccount);
            _customer.EncryptBankAccount(cipher);
        }
        return this;
    }
} 