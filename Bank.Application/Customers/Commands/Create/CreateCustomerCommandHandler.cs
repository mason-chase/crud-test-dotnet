using Bank.Application.Abstraction.Messaging;
using Bank.Domain.Customers;

namespace Bank.Application.Customers.Commands.Create;

public class CreateCustomerCommandHandler : ICommandHandler<CreateCustomerCommand, int>
{
    private readonly ICustomerRepository _repository;

    public CreateCustomerCommandHandler(ICustomerRepository repository)
    {
        _repository = repository;
    }
    public async Task<int> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = Customer.create(request.FirstName,
                                       request.LastName,
                                       request.DateOfBirth,
                                       request.PhoneNumber,
                                       request.Email,
                                       request.BankAccount);
        _repository.AddAsync(customer);
        return customer.Id;
    }
}
