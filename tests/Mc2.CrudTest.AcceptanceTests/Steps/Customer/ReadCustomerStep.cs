using FluentAssertions;
using Mc2.CrudTest.AcceptanceTests.Drivers;
using Mc2.CrudTest.Application.Customers.DTOs;
using Mc2.CrudTest.Presentation.Server.Contracts.DTOs;
using Newtonsoft.Json;
using System.Net;
using TechTalk.SpecFlow.Assist;

namespace Mc2.CrudTest.AcceptanceTests.Steps.Customer
{
    [Binding]
    public class ReadCustomerStep
    {
        private readonly ScenarioContext _scenarioContext;
        private CustomerDto? _createdCustomer;

        public ReadCustomerStep(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        private CustomerDriver Driver => (CustomerDriver)_scenarioContext["CustomerDriver"];


        [Given(@"the following customer exists:")]
        public async Task GivenTheFollowingCustomerExists(Table table)
        {
            var row = table.Rows[0];

            await Driver.CreateCustomerAsync(row["FirstName"], row["LastName"], row["Email"], row["PhoneNumber"], row["BankAccountNumber"], DateTime.Parse(row["DateOfBirth"]));
            var id = await Driver.ExtractCustomerIdFromLastResponseAsync();
            _createdCustomer = new CustomerDto
            {
                Id = id,
                FirstName = row["FirstName"],
                LastName = row["LastName"],
                Email = row["Email"],
                PhoneNumber = row["PhoneNumber"],
                BankAccountNumber = row["BankAccountNumber"],
                DateOfBirth = DateTime.Parse(row["DateOfBirth"])
            };
        }

        [When(@"the client requests all customers")]
        public async Task WhenTheClientRequestsAllCustomers()
        {
            await Driver.GetAllCustomersAsync();
        }

        [Then(@"the response should contain the created customer")]
        public async Task ThenTheResponseShouldContainTheCreatedCustomer()
        {
            var lastReponseContent = await Driver.GetLastResponseContentAsync();
            var customers = JsonConvert.DeserializeObject<List<CustomerDto>>(lastReponseContent);
            customers.Should().ContainEquivalentOf(_createdCustomer);
        }

        [When(@"the client requests the customer by id")]
        public async Task WhenTheClientRequestsTheCustomerById()
        {
            await Driver.GetCustomerAsync(_createdCustomer!.Id);
        }

        [Then(@"the response should be the created customer")]
        public async Task ThenTheResponseShouldBeTheCreatedCustomer()
        {
            var lastReponseContent = await Driver.GetLastResponseContentAsync();
            var customer =  JsonConvert.DeserializeObject<CustomerDto>(lastReponseContent);
            customer.Should().BeEquivalentTo(_createdCustomer);
        }
    }
}
