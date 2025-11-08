namespace Mc2.CrudTest.Presentation.Server.Application.Commands
{
    public record CreateCustomerCommand(
        string FirstName,
        string LastName,
        DateTime DateOfBirth,
        long PhoneNumber,
        string Email,
        string BankAccountNumber
    );
}
