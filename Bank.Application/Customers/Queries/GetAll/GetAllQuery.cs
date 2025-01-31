using Bank.Application.Abstraction.Messaging;
using Bank.Application.Customers.Queries.GetById;
using Mc2.CrudTest.Presentation.Shared;

namespace Bank.Application.Customers.Queries.GetAll;

public class GetAllQuery : IQuery<Result<List<CustomerGetDto>>> { }
