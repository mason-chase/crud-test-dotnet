using FluentAssertions;
using Mc2.CrudTest.AcceptanceTests.Drivers;
using System.Net;
using System.Threading.Tasks;

namespace Mc2.CrudTest.AcceptanceTests.Steps.Customer
{
    [Binding]
    public class CreateCustomerSteps
    {
        private readonly CustomerDriver _driver;

        public CreateCustomerSteps(CustomerDriver driver)
        {
            _driver = driver;
        }

        [Given(@"a customer exists with email ""(.*)""")]
        public async Task GivenACustomerExistsWithEmail(string email)
        {
            await _driver.CreateCustomerAsync("Jane", "Doe", email, "+989123456789", "IR820540102680020817909002", new DateTime(1991, 1, 1));
        }

        [Given(@"a customer exists with name ""(.*)"" ""(.*)"" and birth date ""(.*)""")]
        public async Task GivenACustomerExistsWithNameAndBirthDate(string firstName, string lastName, DateTime dob)
        {
            await _driver.CreateCustomerAsync(firstName, lastName, "another@example.com", "+989123456789", "IR820540102680020817909002", dob);
        }

        [When(@"I create a customer with:")]
        public async Task WhenICreateACustomerWith(Table table)
        {
            var row = table.Rows[0];
            await _driver.CreateCustomerAsync(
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
            _driver.LastResponse.StatusCode.Should().Be((HttpStatusCode)code);
        }

        [Then(@"the error message should contain ""(.*)""")]
        public async Task ThenErrorMessageShouldContain(string message)
        {
            var responseContent = await _driver.GetLastResponseContentAsync();
            responseContent.Should().Contain(message);
        }

        [Then(@"the customer with email ""(.*)"" should exist")]
        public async Task ThenCustomerShouldExist(string email)
        {
            var customer = await _driver.GetCustomerByEmailAsync(email);
            customer.Should().NotBeNull();
        }
    }

}
