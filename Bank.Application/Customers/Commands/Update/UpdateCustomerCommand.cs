using Bank.Application.Abstraction.Messaging;
using Mc2.CrudTest.Presentation.Shared;

namespace Bank.Application.Customers.Commands.Update;

public record UpdateCustomerCommand(int Id,
                              string FirstName,
                              string LastName,
                              DateTime DateOfBirth,
                              string PhoneNumber,
                              string Email,
                              string BankAccount) : ICommand<Result<int>>;
