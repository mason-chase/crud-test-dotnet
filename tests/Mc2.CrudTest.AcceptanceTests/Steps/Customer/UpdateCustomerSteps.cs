using FluentAssertions;
using Mc2.CrudTest.AcceptanceTests.Drivers;
using Mc2.CrudTest.Presentation.Server.Contracts.DTOs;

namespace Mc2.CrudTest.AcceptanceTests.Steps.Customer
{
    [Binding]
    public class UpdateCustomerSteps
    {
        private readonly ScenarioContext _scenarioContext;
        private readonly CustomerDriver Driver;
        private Guid _existingCustomerId;

        public UpdateCustomerSteps(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
            Driver = (CustomerDriver)_scenarioContext[nameof(CustomerDriver)];
        }

        [Given(@"a customer exists with Id ""(.*)""")]
        public async Task GivenACustomerExistsWithId(string id)
        {
            _existingCustomerId = Guid.Parse(id);
        }

        [Given(@"no customer exists with Id ""(.*)""")]
        public void GivenNoCustomerExistsWithId(string id)
        {
            _existingCustomerId = Guid.Parse(id);
        }

        [When(@"I update the customer with Id ""(.*)"" with valid data")]
        public async Task WhenIUpdateTheCustomerWithIdWithValidData(string id, Table table)
        {
            var row = table.Rows[0];
            var response = await Driver.UpdateCustomerAsync(
                Guid.Parse(id),
                row["FirstName"],
                row["LastName"],
                row["Email"],
                row["PhoneNumber"],
                row["BankAccountNumber"],
                DateTime.Parse(row["DateOfBirth"]));
        }

        [When(@"I update the customer with Id ""(.*)"" with invalid data")]
        public async Task WhenIUpdateTheCustomerWithIdWithInvalidData(string id, Table table)
        {
            var row = table.Rows[0];
            var response = await Driver.UpdateCustomerAsync(
                Guid.Parse(id),
                row["FirstName"],
                row["LastName"],
                row["Email"],
                row["PhoneNumber"],
                row["BankAccountNumber"],
                DateTime.Parse(row["DateOfBirth"]));
        }

        [Then(@"the update should be successful")]
        public void ThenTheUpdateShouldBeSuccessful()
        {
            Driver.LastResponse.IsSuccessStatusCode.Should().BeTrue();
        }

        [Then(@"the update should fail with not found error")]
        public void ThenTheUpdateShouldFailWithNotFoundError()
        {
            Driver.LastResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
        }

        [Then(@"the update should fail with validation errors")]
        public async Task ThenTheUpdateShouldFailWithValidationErrors()
        {
            Driver.LastResponse.IsSuccessStatusCode.Should().BeFalse();

            var content = await Driver.GetLastResponseContentAsync();
            content.Should().Contain("Errors");
        }
    }
}
