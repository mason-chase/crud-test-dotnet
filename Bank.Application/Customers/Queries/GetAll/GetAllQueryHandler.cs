using Bank.Application.Abstraction.Messaging;
using Bank.Application.Customers.Queries.GetById;
using Bank.Domain.Customers;
using Mc2.CrudTest.Presentation.Shared;
using System.Linq;

namespace Bank.Application.Customers.Queries.GetAll;


public class GetAllQueryHandler : IQueryHandler<GetAllQuery, Result<List<CustomerGetDto>>>
{
    private readonly ICustomerRepository _repository;

    public GetAllQueryHandler(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<List<CustomerGetDto>>> Handle(GetAllQuery request, CancellationToken cancellationToken)
    {
        var costumers = _repository.GetAllasync().ToList().OrderByDescending(c => c.Id);
        return Result<List<CustomerGetDto>>.Success(costumers.Select(x => new CustomerGetDto
        {
            Id = x.Id,
            PhoneNumber = x.PhoneNumber,
            FirstName = x.FirstName,
            Email = x.Email,
            DateOfBirth = x.DateOfBirth,
            BankAccountNumber = x.BankAccountNumber,
            LastName = x.LastName
        }).ToList());
    }
}
