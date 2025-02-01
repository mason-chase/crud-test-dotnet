using Bank.Application.Customers.Commands.Delete;
using Bank.Domain.Customers;
using FluentAssertions;
using Mc2.CrudTest.Presentation.Shared;

namespace Mc2.CrudTest.AcceptanceTests.Steps
{
    [Binding]
    [Scope(Tag = "DeleteCustomer")]
    public sealed class DeleteCustomerStepDefinitions
    {
        private readonly ScenarioContext _scenarioContext;
        private readonly ICustomerRepository _customerRepository;
        private Result<int> _result;

        public DeleteCustomerStepDefinitions(ScenarioContext scenarioContext, ICustomerRepository customerRepository)
        {
            _scenarioContext = scenarioContext;
            _customerRepository = customerRepository;
        }

        [Given(@"a customer with ID (.*) exists with first name ""(.*)"", last name ""(.*)"", and date of birth (.*)")]
        public async Task GivenACustomerWithIDExists(int id, string firstName, string lastName, DateTime dateOfBirth)
        {
            var customer = Customer.create(firstName, lastName, dateOfBirth, "12346789", "example@example.com", "123456");
            customer.Id = id;
            _customerRepository.AddAsync(customer);
        }

        //[Given(@"no customer with ID (.*) exists")]
        //public void GivenNoCustomerWithIDExists(int id)
        //{
        //}

        [When(@"the delete customer command is handled for ID (.*)")]
        public async Task WhenTheDeleteCustomerCommandIsHandled(int id)
        {
            var command = new DeletCustomerCommand(id);
            var handler = new DeleteCustomerCommandHandler(_customerRepository);
            _result = await handler.Handle(command, CancellationToken.None);
        }

        [Then(@"the result should be success with customer id (.*)")]
        public void ThenTheResultShouldBeSuccessWithCustomerId(int id)
        {
            _result.IsSuccess.Should().BeTrue();
            _result.Value.Should().Be(id);
        }
    }
}
