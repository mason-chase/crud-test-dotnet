using Bank.Application.Abstraction.Messaging;

namespace Bank.Application.Customers.Commands.Create;

public record CreateCustomerCommand(string FirstName,
                              string LastName,
                              DateTime DateOfBirth,
                              string PhoneNumber,
                              string Email,
                              string BankAccount) : ICommand<int>;
