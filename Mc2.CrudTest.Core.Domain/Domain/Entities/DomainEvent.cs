using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc2.CrudTest.Core.Domain.Entities
{
    public abstract class DomainEvent
    {
        public Guid AggregateId { get; }
        public DateTime Timestamp { get; } = DateTime.UtcNow;
        protected DomainEvent(Guid aggregateId) => AggregateId = aggregateId;
    }


    public class CustomerCreatedEvent : DomainEvent
    {
        public string FirstName { get; }
        public string LastName { get; }
        public DateTime DateOfBirth { get; }
        public string PhoneNumber { get; }
        public string Email { get; }
        public string BankAccountNumber { get; }
        public CustomerCreatedEvent(Guid id, string firstName, string lastName, DateTime dob, string phone, string email, string bankAcc) : base(id)
        {
            FirstName = firstName;
            LastName = lastName;
            DateOfBirth = dob;
            PhoneNumber = phone;
            Email = email;
            BankAccountNumber = bankAcc;
        }
    }

    public class CustomerUpdatedEvent : DomainEvent
    {
        public string FirstName { get; }
        public string LastName { get; }
        public DateTime DateOfBirth { get; }
        public string PhoneNumber { get; }
        public string Email { get; }
        public string BankAccountNumber { get; }
        public CustomerUpdatedEvent(Guid id, string firstName, string lastName, DateTime dob, string phone, string email, string bankAcc) : base(id)
        {
            FirstName = firstName;
            LastName = lastName;
            DateOfBirth = dob;
            PhoneNumber = phone;
            Email = email;
            BankAccountNumber = bankAcc;
        }
    }

    public class CustomerDeletedEvent : DomainEvent
    {
        public CustomerDeletedEvent(Guid id) : base(id) { }
    }
}
