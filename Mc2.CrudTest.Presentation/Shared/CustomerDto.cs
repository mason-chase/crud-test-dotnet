namespace Mc2.CrudTest.Presentation.Shared
{
    public record CustomerDto(Guid Id, string FirstName, string LastName, DateTime DateOfBirth, string PhoneNumber, string Email, string BankAccountNumber);
}