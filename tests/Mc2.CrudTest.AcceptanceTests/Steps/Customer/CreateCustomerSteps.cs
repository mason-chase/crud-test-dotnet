using FluentAssertions;
using Mc2.CrudTest.AcceptanceTests.Drivers;
using System.Net;

namespace Mc2.CrudTest.AcceptanceTests.Steps.Customer
{
    [Binding]
    public class CreateCustomerSteps
    {
        private readonly ScenarioContext _scenarioContext;

        public CreateCustomerSteps(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        private CustomerDriver Driver => (CustomerDriver)_scenarioContext["CustomerDriver"];

        [Given(@"a customer exists with email ""(.*)""")]
        public async Task GivenACustomerExistsWithEmail(string email)
        {
            await Driver.CreateCustomerAsync("Jane", "Doe", email, "+989123456789", "IR820540102680020817909002", new DateTime(1991, 1, 1));
        }

        [Given(@"a customer exists with name ""(.*)"" ""(.*)"" and birth date ""(.*)""")]
        public async Task GivenACustomerExistsWithNameAndBirthDate(string firstName, string lastName, DateTime dob)
        {
            await Driver.CreateCustomerAsync(firstName, lastName, "another@example.com", "+989123456789", "IR820540102680020817909002", dob);
        }

        [When(@"I create a customer with:")]
        public async Task WhenICreateACustomerWith(Table table)
        {
            var row = table.Rows[0];
            await Driver.CreateCustomerAsync(
                row["FirstName"],
                row["LastName"],
                row["Email"],
                row["PhoneNumber"],
                row["BankAccountNumber"],
                DateTime.Parse(row["DateOfBirth"])
            );
        }

        [Then(@"the response status code should be (.*)")]
        public void ThenTheResponseStatusCodeShouldBe(int code)
        {
            Driver.LastResponse.StatusCode.Should().Be((HttpStatusCode)code);
        }

        [Then(@"the error message should contain ""(.*)""")]
        public async Task ThenErrorMessageShouldContain(string message)
        {
            var responseContent = await Driver.GetLastResponseContentAsync();
            responseContent.Should().Contain(message);
        }

        [Then(@"the customer with email ""(.*)"" should exist")]
        public async Task ThenCustomerShouldExist(string email)
        {
            var customer = await Driver.GetCustomerByEmailAsync(email);
            customer.Should().NotBeNull();
        }
    }

}
