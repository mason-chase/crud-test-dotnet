using Bank.Application.Customers.Commands.Create;
using Bank.Domain.Customers;
using FluentAssertions;
using Mc2.CrudTest.Presentation.Shared;

namespace Mc2.CrudTest.AcceptanceTests.Steps;

[Binding]
public sealed class CreateCustomerStepDefinitions
{
    private readonly ScenarioContext _scenarioContext;
    private readonly ICustomerRepository _customerRepository;
    private Result<int> _result;

    public CreateCustomerStepDefinitions(ScenarioContext scenarioContext,
                                         ICustomerRepository  customerRepository)
    {
        _scenarioContext = scenarioContext;
        _customerRepository = customerRepository;
    }

    [Given("a customer with first name (.*), last name (.*) and date of birth (.*)")]
    public void GivenACustomer(string firstName, string lastName, DateTime dateOfBirth)
    {
        _scenarioContext.Set(new CreateCustomerCommand(firstName, lastName, dateOfBirth,"12346789",
                                                      "example@example.com", "123456"));

    }


    [When("the create customer command is handled")]
    public async Task WhenTheCreateCustomerCommandIsHandled()
    {
        var handler = new CreateCustomerCommandHandler(_customerRepository);
        var command = _scenarioContext.Get<CreateCustomerCommand>();
        _result = await handler.Handle(command, CancellationToken.None);
    }

    [Then("the result should be success with customer id")]
    public void ThenTheResultShouldBeSuccessWithCustomerId()
    {
        _result.IsSuccess.Should().BeTrue();
        _result.Value.Should().BeGreaterThan(0);
    }

}