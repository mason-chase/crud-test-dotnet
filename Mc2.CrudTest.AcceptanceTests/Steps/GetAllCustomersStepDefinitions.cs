using Bank.Application.Customers.Queries.GetAll;
using Bank.Domain.Customers;
using FluentAssertions;
using Mc2.CrudTest.Presentation.Shared;
using TechTalk.SpecFlow;
using System.Collections.Generic;
using System.Threading.Tasks;
using Bank.Application.Customers.Queries.GetById;
using Moq;

namespace Mc2.CrudTest.AcceptanceTests.Steps
{
    [Binding]
    public sealed class GetAllCustomersStepDefinitions
    {
        private readonly ScenarioContext _scenarioContext;
        private readonly ICustomerRepository _customerRepository;
        private Result<List<CustomerGetDto>> _result;

        public GetAllCustomersStepDefinitions(ScenarioContext scenarioContext, ICustomerRepository customerRepository)
        {
            _scenarioContext = scenarioContext;
            _customerRepository = customerRepository;
        }

        [Given("there are customers in the database")]
        public void GivenThereAreCustomersInTheDatabase()
        {

            var customers = new List<Customer>
            {
               Customer.create("Ali", "Daie", DateTime.Now.AddYears(-30),"123456789", "example@example.com", "123456"),
                Customer.create("Sara", "Daie", DateTime.Now.AddYears(-31),"123456789", "examplae@example.com", "123456")
            };

            var mockRepository = new Mock<ICustomerRepository>();
            mockRepository.Setup(r => r.GetAllasync()).Returns(customers.AsQueryable());

            _scenarioContext.Set(mockRepository.Object);
        }

        [When("the get all customers query is handled")]
        public async Task WhenTheGetAllCustomersQueryIsHandled()
        {
            var repository = _scenarioContext.Get<ICustomerRepository>();
            var handler = new GetAllQueryHandler(repository);
            var query = new GetAllQuery();
            _result = await handler.Handle(query, CancellationToken.None);
        }

        [Then("the result should be success with the list of customers")]
        public void ThenTheResultShouldBeSuccessWithTheListOfCustomers()
        {
            _result.IsSuccess.Should().BeTrue();
            _result.Value.Should().NotBeNull();
            _result.Value.Should().HaveCount(2);
            _result.Value[0].FirstName.Should().Be("Ali");
            _result.Value[1].FirstName.Should().Be("Sara");
        }
    }
}
