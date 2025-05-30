using FluentAssertions;
using Mc2.CrudTest.AcceptanceTests.Drivers;
using System.Net;

namespace Mc2.CrudTest.AcceptanceTests.Steps.Customer
{
    [Binding]
    public class DeleteCustomerSteps
    {
        private readonly ScenarioContext _scenarioContext;
        private readonly CustomerDriver Driver;

        public DeleteCustomerSteps(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
            Driver = (CustomerDriver)_scenarioContext[nameof(CustomerDriver)];
        }

        [Given("a valid customer exists")]
        public async Task GivenAValidCustomerExists()
        {
            await Driver.CreateCustomerAsync("Delete", "Me", "deleteme@example.com", "+989123456789", "IR820540102680020817909002", new DateTime(1990, 1, 1));
            var createdId = await Driver.ExtractCustomerIdFromLastResponseAsync();
            _scenarioContext["CustomerId"] = createdId;
        }

        [When("I delete the customer")]
        public async Task WhenIDeleteTheCustomer()
        {
            var id = (Guid)_scenarioContext["CustomerId"];
            await Driver.DeleteCustomerAsync(id);
        }

        [When("I delete a customer with a non-existent ID")]
        public async Task WhenIDeleteANonExistentCustomer()
        {
            await Driver.DeleteCustomerAsync(Guid.NewGuid());
        }

        [Then("the customer should no longer exist")]
        public async Task ThenCustomerShouldNoLongerExist()
        {
            var id = (Guid)_scenarioContext["CustomerId"];
            var response = await Driver.GetCustomerAsync(id);
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Then("I should receive a not found response")]
        public void ThenIShouldReceiveNotFoundResponse()
        {
            Driver.LastResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }
    }
}
