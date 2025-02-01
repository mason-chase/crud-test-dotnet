using Bank.Application.Customers.Queries.GetById;
using Bank.Domain.Customers;
using FluentAssertions;
using Mc2.CrudTest.Presentation.Shared;

namespace Mc2.CrudTest.AcceptanceTests.Steps;

[Binding]
public sealed class GetByIdStepDefinitions
{
    private readonly ScenarioContext _scenarioContext;
    private readonly ICustomerRepository _repository;
    private Result<CustomerGetDto> _result;

    public GetByIdStepDefinitions(ScenarioContext scenarioContext, ICustomerRepository repository)
    {
        _scenarioContext = scenarioContext;
        _repository = repository;
    }

    [Given("a customer exists with id (.*)")]
    public void GivenACustomerExistsWithId(int id)
    {
        var customer = Customer.create("Ali", "Daie", DateTime.Now.AddYears(-30),
                                        "123456789", "example@example.com", "123456");

        _repository.AddAsync(customer);
    }

    [When("the get customer by id query is handled")]
    public async Task WhenTheGetCustomerByIdQueryIsHandled()
    {
        var handler = new GetByIdQueryHandler(_repository);
        var query = new GetByIdQuery(1);
        _result = await handler.Handle(query, CancellationToken.None);
    }

    [Then("the result should be success with customer details")]
    public void ThenTheResultShouldBeSuccessWithCustomerDetails()
    {
        _result.IsSuccess.Should().BeTrue();
        _result.Value.Should().NotBeNull();
        _result.Value.FirstName.Should().Be("Ali");
        _result.Value.LastName.Should().Be("Daie");
    }
}

