namespace Mc2.CrudTest.Core.Application.DTOs
{
    public record CustomerDto(Guid Id, string FirstName, string LastName, DateTime DateOfBirth, string PhoneNumber, string Email, string BankAccountNumber);
}
