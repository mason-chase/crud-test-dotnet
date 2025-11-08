using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using FluentAssertions;
using TechTalk.SpecFlow;
using TechTalk.SpecFlow.Assist;
using TechTalk.SpecFlow;


namespace Mc2.CrudTest.AcceptanceTests.Steps
{
    [Binding]
    public class StepDefinitions
    {
        private readonly ScenarioContext _scenarioContext;
        private readonly HttpClient _client;
        private HttpResponseMessage _response;
        private dynamic _createdCustomer;

        public StepDefinitions(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
            _client = new HttpClient { BaseAddress = new Uri("https://localhost:7045") };
        }

        [Given(@"the system is running")]
        public void GivenTheSystemIsRunning()
        {
            _client.Should().NotBeNull();
        }

        [Given(@"the customer database is empty")]
        public async Task GivenTheCustomerDatabaseIsEmpty()
        {
            await _client.DeleteAsync("/api/customer/clear");
        }

        [Given(@"I have entered the following customer information")]
        public void GivenIHaveEnteredTheFollowingCustomerInformation(Table table)
        {
            var customer = table.CreateDynamicInstance();
            _scenarioContext["customerPayload"] = customer;
        }

        [When(@"I create a new customer")]
        public async Task WhenICreateANewCustomer()
        {
            var payload = _scenarioContext["customerPayload"];
            _response = await _client.PostAsJsonAsync("/api/customer", payload);
            _response.EnsureSuccessStatusCode();
            _createdCustomer = payload;
        }

        [Then(@"the customer should be successfully created")]
        public void ThenTheCustomerShouldBeSuccessfullyCreated()
        {
            _response.IsSuccessStatusCode.Should().BeTrue();
        }

        [When(@"I request the list of all customers")]
        public async Task WhenIRequestTheListOfAllCustomers()
        {
            _response = await _client.GetAsync("/api/customer");
            _response.EnsureSuccessStatusCode();
        }

        [Then(@"the list should contain (.*) customer")]
        public async Task ThenTheListShouldContainCustomer(int expectedCount)
        {
            var customers = await _response.Content.ReadFromJsonAsync<dynamic[]>();
            customers.Should().HaveCount(expectedCount);
        }

        [Then(@"the customer's first name should be ""(.*)""")]
        public async Task ThenTheCustomersFirstNameShouldBe(string expectedFirstName)
        {
            var customers = await _response.Content.ReadFromJsonAsync<dynamic[]>();
            ((string)customers[0].firstName).Should().Be(expectedFirstName);
        }

        [When(@"I update the customer email to ""(.*)""")]
        public async Task WhenIUpdateTheCustomerEmailTo(string newEmail)
        {
            dynamic customer = _createdCustomer;
            customer.email = newEmail;
            _response = await _client.PutAsJsonAsync("/api/customer", (object)customer);
            _response.EnsureSuccessStatusCode();
        }

        [Then(@"the customer email should be updated successfully")]
        public void ThenTheCustomerEmailShouldBeUpdatedSuccessfully()
        {
            _response.IsSuccessStatusCode.Should().BeTrue();
        }

        [When(@"I delete the customer")]
        public async Task WhenIDeleteTheCustomer()
        {
            dynamic customer = _createdCustomer;
            var email = customer.email;
            _response = await _client.DeleteAsync($"/api/customer/{email}");
            _response.EnsureSuccessStatusCode();
        }

        [Then(@"the customer should no longer exist in the list")]
        public async Task ThenTheCustomerShouldNoLongerExistInTheList()
        {
            var res = await _client.GetAsync("/api/customer");
            var customers = await res.Content.ReadFromJsonAsync<dynamic[]>();
            customers.Should().BeEmpty();
        }
    }
}
