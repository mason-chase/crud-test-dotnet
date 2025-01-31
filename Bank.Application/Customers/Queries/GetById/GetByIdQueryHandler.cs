using Bank.Application.Abstraction.Messaging;
using Bank.Domain.Customers;
using Mc2.CrudTest.Presentation.Shared;

namespace Bank.Application.Customers.Queries.GetById;


public class GetByIdQueryHandler : IQueryHandler<GetByIdQuery, Result<CustomerGetDto>>
{
    private readonly ICustomerRepository _repository;

    public GetByIdQueryHandler(ICustomerRepository repository)
    {
        _repository = repository;
    }
    public async Task<Result<CustomerGetDto>> Handle(GetByIdQuery request, CancellationToken cancellationToken)
    {
        var costumer = await _repository.FindByIdAsyn(request.Id);
        if (costumer == null)
        {
            return Result<CustomerGetDto>.Failure("costumer not found.");
        }

        return Result<CustomerGetDto>.Success(new CustomerGetDto
        {
            Id = costumer.Id,
            BankAccountNumber = costumer.BankAccountNumber,
            DateOfBirth = costumer.DateOfBirth,
            Email = costumer.Email,
            FirstName = costumer.FirstName,
            LastName = costumer.LastName,
            PhoneNumber = costumer.PhoneNumber
        });
    }

}
