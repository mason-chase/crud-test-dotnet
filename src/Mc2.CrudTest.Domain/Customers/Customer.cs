namespace Mc2.CrudTest.Domain.Customers
{
    public class Customer
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public DateTime DateOfBirth { get; set; }

        public string PhoneNumber { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string BankAccountNumber { get; set; } = default!;
    }
}
