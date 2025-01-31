using Bank.Application.Abstraction.Messaging;
using Mc2.CrudTest.Presentation.Shared;

namespace Bank.Application.Customers.Commands.Create;

public record CreateCustomerCommand(string FirstName,
                              string LastName,
                              DateTime DateOfBirth,
                              string PhoneNumber,
                              string Email,
                              string BankAccount) : ICommand<Result<int>>;
