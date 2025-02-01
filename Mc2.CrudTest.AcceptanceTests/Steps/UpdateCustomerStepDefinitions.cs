using Bank.Application.Customers.Commands.Update;
using Bank.Domain.Customers;
using FluentAssertions;
using Mc2.CrudTest.Presentation.Shared;

namespace Mc2.CrudTest.AcceptanceTests.Steps
{
    [Binding]
    [Scope(Tag = "UpdateCustomer")]
    public sealed class UpdateCustomerStepDefinitions
    {
        private readonly ScenarioContext _scenarioContext;
        private readonly ICustomerRepository _customerRepository;
        private Result<int> _result;

        public UpdateCustomerStepDefinitions(ScenarioContext scenarioContext, ICustomerRepository customerRepository)
        {
            _scenarioContext = scenarioContext;
            _customerRepository = customerRepository;
        }


        [Given(@"a customer with ID (.*) exists with first name ""(.*)"", last name ""(.*)"", and date of birth (.*)")]
        public void GivenACustomerWithIDExists(int id, string firstName, string lastName, DateTime dateOfBirth)
        {
            var customer = Customer.create(firstName, lastName, dateOfBirth, "12346789", "example@example.com", "123456");
            customer.Id = id;
            _customerRepository.AddAsync(customer);
        }


        [When("the update customer command is handled with first name \"(.*)\", last name \"(.*)\", and date of birth (.*) for ID (.*)")]
        public async Task WhenTheUpdateCustomerCommandIsHandled(string firstName, string lastName, DateTime dateOfBirth, int id)
        {
            var command = new UpdateCustomerCommand( id, firstName, lastName, dateOfBirth,  "12346789",  "example@example.com",  "123456" );
            var handler = new UpdateCustomerCommandHandler(_customerRepository);
            _result = await handler.Handle(command, CancellationToken.None);
        }

        [Then("the result should be success with customer id (.*)")]
        public void ThenTheResultShouldBeSuccessWithCustomerId(int id)
        {
            _result.IsSuccess.Should().BeTrue();
            _result.Value.Should().Be(id);
        }
    }
}
