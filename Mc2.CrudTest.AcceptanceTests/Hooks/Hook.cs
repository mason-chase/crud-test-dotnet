using System;
using System.Threading.Tasks;
using TechTalk.SpecFlow;
using Mc2.CrudTest.AcceptanceTests.Drivers;

namespace Mc2.CrudTest.AcceptanceTests.Hooks
{
    [Binding]
    public class Hooks
    {
        private readonly Driver _driver;

        public Hooks(Driver driver)
        {
            _driver = driver;
        }

        [BeforeScenario]
        public async Task BeforeScenario()
        {
            Console.WriteLine("Starting new test scenario...");
        }

        [AfterScenario]
        public async Task AfterScenario()
        {
            _driver.Dispose();
            Console.WriteLine("Scenario finished. Resources cleaned up.");
        }
    }
}
