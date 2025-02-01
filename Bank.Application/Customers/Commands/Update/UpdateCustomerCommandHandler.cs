using Bank.Application.Abstraction.Messaging;
using Bank.Domain.Customers;
using Mc2.CrudTest.Presentation.Shared;

namespace Bank.Application.Customers.Commands.Update;

public class UpdateCustomerCommandHandler : ICommandHandler<UpdateCustomerCommand,Result<int>>
{
    private readonly ICustomerRepository _repository;

    public UpdateCustomerCommandHandler(ICustomerRepository repository)
    {
        _repository = repository;
    }
    public async Task<Result<int>> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _repository.FindByIdAsyn(request.Id);
        if (customer == null)
        {
            return Result<int>.Failure("Customer does not exists");
        }
        if (_repository.FindByFilterasync(request.Id,request.FirstName, request.LastName, request.DateOfBirth))
        {
            return Result<int>.Failure("Customer already exists");
        }
        customer.Update (request.FirstName,
                         request.LastName,
                         request.DateOfBirth,
                         request.PhoneNumber,
                         request.Email,
                         request.BankAccount);
        _repository.UpdateAsync(customer);
        return Result<int>.Success(customer.Id);
    }
}
