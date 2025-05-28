using Mc2.CrudTest.AcceptanceTests.Drivers;
using Mc2.CrudTest.Presentation;
using Microsoft.AspNetCore.Mvc.Testing;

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
            _factory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.ConfigureServices(services =>
                    {
                    });
                });

            var client = _factory.CreateClient();
            var customerDriver = new CustomerDriver(client);

            _scenarioContext[nameof(CustomerDriver)] = customerDriver;
        }

        [AfterScenario]
        public void AfterScenario()
        {
            _factory?.Dispose();
        }
    }
}