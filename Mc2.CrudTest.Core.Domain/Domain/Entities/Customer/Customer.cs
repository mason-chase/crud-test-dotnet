namespace Mc2.CrudTest.Core.Domain.Entities
{
    public class Customer : AggregateRoot
    {
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public DateTime DateOfBirth { get; private set; }
        public string PhoneNumber { get; private set; }
        public string Email { get; private set; }
        public string BankAccountNumber { get; private set; }

        private Customer() { }

        public static Customer Create(string firstName, string lastName, DateTime dob, string phone, string email, string bankAcc)
        {
            var cust = new Customer { FirstName = firstName, LastName = lastName, DateOfBirth = dob, PhoneNumber = phone, Email = email, BankAccountNumber = bankAcc };
            cust.AddEvent(new CustomerCreatedEvent(cust.Id, firstName, lastName, dob, phone, email, bankAcc));
            return cust;
        }

        public void Update(string firstName, string lastName, DateTime dob, string phone, string email, string bankAcc)
        {
            FirstName = firstName;
            LastName = lastName;
            DateOfBirth = dob;
            PhoneNumber = phone;
            Email = email;
            BankAccountNumber = bankAcc;
            AddEvent(new CustomerUpdatedEvent(Id, firstName, lastName, dob, phone, email, bankAcc));
        }

        public void Delete()
        {
            AddEvent(new CustomerDeletedEvent(Id));
        }

        public void Apply(CustomerCreatedEvent ev)
        {
            Id = ev.AggregateId;
            FirstName = ev.FirstName;
            LastName = ev.LastName;
            DateOfBirth = ev.DateOfBirth;
            PhoneNumber = ev.PhoneNumber;
            Email = ev.Email;
            BankAccountNumber = ev.BankAccountNumber;
        }

        public void Apply(CustomerUpdatedEvent ev)
        {
            FirstName = ev.FirstName;
            LastName = ev.LastName;
            DateOfBirth = ev.DateOfBirth;
            PhoneNumber = ev.PhoneNumber;
            Email = ev.Email;
            BankAccountNumber = ev.BankAccountNumber;
        }

    }
}