using Mc2.CrudTest.AcceptanceTests.Drivers;
using Mc2.CrudTest.Presentation;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Mc2.CrudTest.AcceptanceTests.Hooks
{
    [Binding]
    public class Hooks
    {
        private readonly ScenarioContext _scenarioContext;
        private WebApplicationFactory<Program>? _factory;

        public Hooks(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [BeforeScenario]
        public void BeforeScenario()
        {
            _factory = new WebApplicationFactory<Mc2.CrudTest.Presentation.Program>();

            var client = _factory.CreateClient();
            var customerDriver = new CustomerDriver(client);

            _scenarioContext["HttpClient"] = client;
            _scenarioContext[nameof(CustomerDriver)] = customerDriver;
        }

        [AfterScenario]
        public void AfterScenario()
        {
            _factory?.Dispose();
        }
    }
}