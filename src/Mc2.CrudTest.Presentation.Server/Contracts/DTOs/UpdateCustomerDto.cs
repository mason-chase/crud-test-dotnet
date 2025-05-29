namespace Mc2.CrudTest.Presentation.Server.Contracts.DTOs
{
    public class UpdateCustomerDto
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
