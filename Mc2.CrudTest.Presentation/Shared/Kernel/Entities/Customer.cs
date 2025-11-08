using Mc2.CrudTest.Presentation.Shared.Kernel.ValueObjects;
using System;

namespace Mc2.CrudTest.Presentation.Shared.Kernel.Entities
{
    public class Customer
    {
        protected Customer() { }

        private Customer(Guid id,
                         string firstName,
                         string lastName,
                         DateTime dateOfBirth,
                         Email email,
                         long phone,
                         BankAccountNumber bankAccount)
        {
            Id = id;
            FirstName = firstName ?? throw new ArgumentNullException(nameof(firstName));
            LastName = lastName ?? throw new ArgumentNullException(nameof(lastName));
            DateOfBirth = dateOfBirth;
            Email = email ?? throw new ArgumentNullException(nameof(email));
            PhoneNumber = phone;
            BankAccountNumber = bankAccount ?? throw new ArgumentNullException(nameof(bankAccount));
        }

        public Guid Id { get; private set; }
        public string FirstName { get; private set; } = null!;
        public string LastName { get; private set; } = null!;
        public DateTime DateOfBirth { get; private set; }
        public Email Email { get; private set; } = null!;
        public long PhoneNumber { get; private set; }
        public BankAccountNumber BankAccountNumber { get; private set; } = null!;

        public static Customer Create(Guid id,
                                      string firstName,
                                      string lastName,
                                      DateTime dateOfBirth,
                                      long phone,
                                      Email email,
                                      BankAccountNumber bankAccount)
        {
            if (id == Guid.Empty) throw new ArgumentException("Id cannot be empty", nameof(id));
            if (string.IsNullOrWhiteSpace(firstName)) throw new ArgumentException("FirstName required", nameof(firstName));
            if (string.IsNullOrWhiteSpace(lastName)) throw new ArgumentException("LastName required", nameof(lastName));

            return new Customer(id, firstName, lastName, dateOfBirth, email, phone, bankAccount);
        }
    }
}
