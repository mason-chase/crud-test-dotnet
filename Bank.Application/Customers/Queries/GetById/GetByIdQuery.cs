using Bank.Application.Abstraction.Messaging;
using Mc2.CrudTest.Presentation.Shared;

namespace Bank.Application.Customers.Queries.GetById;

public class GetByIdQuery : IQuery<Result<CustomerGetDto>>
{
    public int Id { get; }

    public GetByIdQuery(int id)
    {
       Id = id;
    }
}