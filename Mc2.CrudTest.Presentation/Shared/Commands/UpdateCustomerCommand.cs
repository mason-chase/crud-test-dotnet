namespace Mc2.CrudTest.Presentation.Shared.Commands
{
    public record UpdateCustomerCommand(Guid Id, string FirstName, string LastName, DateTime DateOfBirth, string PhoneNumber, string Email, string BankAccountNumber);
}