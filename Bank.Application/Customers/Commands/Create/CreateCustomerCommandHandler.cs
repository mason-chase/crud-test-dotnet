using Bank.Application.Abstraction.Messaging;
using Bank.Domain.Customers;
using Mc2.CrudTest.Presentation.Shared;

namespace Bank.Application.Customers.Commands.Create;

public class CreateCustomerCommandHandler : ICommandHandler<CreateCustomerCommand,Result<int>>
{
    private readonly ICustomerRepository _repository;

    public CreateCustomerCommandHandler(ICustomerRepository repository)
    {
        _repository = repository;
    }
    public async Task<Result<int>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        if (_repository.FindByFilterasync(null,request.FirstName, request.LastName, request.DateOfBirth))
        {
            return Result<int>.Failure("Customer already exists");
        }
        var customer = Customer.create(request.FirstName,
                                       request.LastName,
                                       request.DateOfBirth,
                                       request.PhoneNumber,
                                       request.Email,
                                       request.BankAccount);
        _repository.AddAsync(customer);
        return Result<int>.Success(customer.Id);
    }
}
