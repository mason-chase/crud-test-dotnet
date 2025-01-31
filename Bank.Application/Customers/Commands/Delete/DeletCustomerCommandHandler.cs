using Bank.Application.Abstraction.Messaging;
using Bank.Domain.Customers;
using Mc2.CrudTest.Presentation.Shared;

namespace Bank.Application.Customers.Commands.Delete;

public class DeleteCustomerCommandHandler : ICommandHandler<DeletCustomerCommand, Result<int>>
{
    private readonly ICustomerRepository _repository;

    public DeleteCustomerCommandHandler(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<int>> Handle(DeletCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _repository.FindByIdAsyn(request.Id);
        if (customer == null)
        {
            return Result<int>.Failure("Customer does not exist");
        }

        _repository.DeleteAsync(customer);
        return Result<int>.Success(customer.Id);
    }
}
