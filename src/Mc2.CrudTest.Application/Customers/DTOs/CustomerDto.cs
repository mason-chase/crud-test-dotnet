namespace Mc2.CrudTest.Application.Customers.DTOs
{
    public class CustomerDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public DateTime DateOfBirth { get; set; }

        public string PhoneNumber { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string BankAccountNumber { get; set; } = default!;
    }
}
