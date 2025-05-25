using Mc2.CrudTest.Presentation.Server.Domain._BASE;
using Mc2.CrudTest.Presentation.Server.Domain.Customers.ValueObjects;

namespace Mc2.CrudTest.Presentation.Server.Domain.Customers.Entities;

public class Customer : Entity
{
    public string FirstName { get; private set; } = default!;

    public string LastName { get; private set; } = default!;

    public DateOfBirth DateOfBirth { get; private set; } = default!;

    public PhoneNumber PhoneNumber { get; private set; } = default!;

    public Email Email { get; private set; } = default!;

    public BankAccountNumber BankAccountNumber { get; private set; } = default!;

    public string FullName => $"{FirstName} {LastName}";

    protected Customer() { }

    private Customer(int id, string firstName, string lastName, DateOfBirth dateOfBirth, PhoneNumber phoneNumber, Email email, BankAccountNumber bankAccountNumber)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        DateOfBirth = dateOfBirth;
        PhoneNumber = phoneNumber;
        Email = email;
        BankAccountNumber = bankAccountNumber;
    }

    public static Customer CreateRaw(
        string firstName,
        string lastName,
        DateOfBirth dateOfBirth,
        PhoneNumber phoneNumber,
        Email email,
        BankAccountNumber bankAccountNumber,
        int? id = null)
    {
        if (string.IsNullOrWhiteSpace(firstName) || firstName.Length < 2 || firstName.Length > 50)
            throw new DomainException("First name must be between 2 and 50 characters and not empty.");

        if (string.IsNullOrWhiteSpace(lastName) || lastName.Length < 2 || lastName.Length > 50)
            throw new DomainException("Last name must be between 2 and 50 characters and not empty.");

        return new Customer(id ?? 0, firstName, lastName, dateOfBirth, phoneNumber, email, bankAccountNumber);
    }

    public void UpdateFirstName(string firstName)
    {
        if (string.IsNullOrWhiteSpace(firstName) || firstName.Length < 2 || firstName.Length > 50)
            throw new DomainException("First name must be between 2 and 50 characters and not empty.");
        FirstName = firstName;
    }

    public void UpdateLastName(string lastName)
    {
        if (string.IsNullOrWhiteSpace(lastName) || lastName.Length < 2 || lastName.Length > 50)
            throw new DomainException("Last name must be between 2 and 50 characters and not empty.");
        LastName = lastName;
    }

    public void UpdatePhoneNumber(string phoneNumber)
    {
        PhoneNumber = PhoneNumber.FromRaw(phoneNumber);
    }

    public void UpdateEmail(string email)
    {
        Email = Email.FromRaw(email);
    }

    public void UpdateDateOfBirth(DateOnly dateOfBirth)
    {
        DateOfBirth = DateOfBirth.FromRaw(dateOfBirth);
    }

    public void UpdateBankAccountNumber(string bankAccountNumber)
    {
        BankAccountNumber = BankAccountNumber.FromRaw(bankAccountNumber);
    }

    public void EncryptBankAccount(string cipher)
    {
        BankAccountNumber = BankAccountNumber.FromDomain(cipher);
    }
}