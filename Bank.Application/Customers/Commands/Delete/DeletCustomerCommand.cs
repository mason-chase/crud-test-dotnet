using Bank.Application.Abstraction.Messaging;
using Mc2.CrudTest.Presentation.Shared;

namespace Bank.Application.Customers.Commands.Delete;

public record DeletCustomerCommand(int Id):ICommand<Result<int>>;
