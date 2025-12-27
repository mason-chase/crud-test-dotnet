using Mc2.CrudTest.Core.Application;
using Mc2.CrudTest.Core.Application.Commands;
using Mc2.CrudTest.Core.Application.DTOs;
using Mc2.CrudTest.Core.Application.Queries.Customer.Mc2.CrudTest.Core.Application.Queries;
using Mc2.CrudTest.Core.Domain.Entities;
using Mc2.CrudTest.Core.Domain.IRepositories;
using Mc2.CrudTest.Infrastructure.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using TechTalk.SpecFlow;
using GetCustomerByIdQuery = Mc2.CrudTest.Core.Application.Queries.Customer.Mc2.CrudTest.Core.Application.Queries.GetCustomerByIdQuery;

namespace Mc2.CrudTest.AcceptanceTests.Steps
{
    [Binding]
    public class CustomerSteps
    {
        private readonly ScenarioContext _scenarioContext;
        private readonly IServiceProvider _serviceProvider;
        private CustomerDto _customer;
        private List<CustomerDto> _customers;
        private Guid _customerId;
        private Exception _exception;

        public CustomerSteps(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
            var services = new ServiceCollection();
            
            services.AddDbContext<Mc2.CrudTest.AppDbContext>(options =>
                options.UseInMemoryDatabase("TestDb_" + Guid.NewGuid()));

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(
                typeof(Customer).Assembly,
                typeof(Repository<Customer>).Assembly));

            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IEventStore, Infrastructure.EventStore>();

            _serviceProvider = services.BuildServiceProvider();
        }

        [Given(@"I have valid customer details")]
        public void GivenIHaveValidCustomerDetails()
        {
            _scenarioContext["FirstName"] = "John";
            _scenarioContext["LastName"] = "Doe";
            _scenarioContext["DateOfBirth"] = new DateTime(1990, 1, 1);
            _scenarioContext["PhoneNumber"] = "+989123456789";
            _scenarioContext["Email"] = "john.doe@example.com";
            _scenarioContext["BankAccountNumber"] = "1234567890";
        }

        [Given(@"there are customers in the database")]
        public async Task GivenThereAreCustomersInTheDatabase()
        {
            var mediator = _serviceProvider.GetRequiredService<IMediator>();
            await mediator.Send(new CreateCustomerCommand("John", "Doe", new DateTime(1990, 1, 1), 
                "+989123456789", "john@example.com", "1234567890"));
            await mediator.Send(new CreateCustomerCommand("Jane", "Smith", new DateTime(1985, 5, 15), 
                "+989123456790", "jane@example.com", "0987654321"));
        }

        [Given(@"a customer exists")]
        public async Task GivenACustomerExists()
        {
            var mediator = _serviceProvider.GetRequiredService<IMediator>();
            _customerId = await mediator.Send(new CreateCustomerCommand("John", "Doe", new DateTime(1990, 1, 1), 
                "+989123456789", "john@example.com", "1234567890"));
            _scenarioContext["CustomerId"] = _customerId;
        }

        [When(@"I create the customer")]
        public async Task WhenICreateTheCustomer()
        {
            var mediator = _serviceProvider.GetRequiredService<IMediator>();
            try
            {
                _customerId = await mediator.Send(new CreateCustomerCommand(
                    _scenarioContext.Get<string>("FirstName"),
                    _scenarioContext.Get<string>("LastName"),
                    _scenarioContext.Get<DateTime>("DateOfBirth"),
                    _scenarioContext.Get<string>("PhoneNumber"),
                    _scenarioContext.Get<string>("Email"),
                    _scenarioContext.Get<string>("BankAccountNumber")));
                _exception = null;
            }
            catch (Exception ex)
            {
                _exception = ex;
            }
        }

        [When(@"I request all customers")]
        public async Task WhenIRequestAllCustomers()
        {
            var mediator = _serviceProvider.GetRequiredService<IMediator>();
            try
            {
                _customers = await mediator.Send(new GetAllCustomersQuery());
                _exception = null;
            }
            catch (Exception ex)
            {
                _exception = ex;
            }
        }

        [When(@"I update the customer details")]
        public async Task WhenIUpdateTheCustomerDetails()
        {
            var mediator = _serviceProvider.GetRequiredService<IMediator>();
            var customerId = _scenarioContext.Get<Guid>("CustomerId");
            try
            {
                await mediator.Send(new UpdateCustomerCommand(customerId, "John", "Updated", 
                    new DateTime(1990, 1, 1), "+989123456789", "john.updated@example.com", "1234567890"));
                _exception = null;
            }
            catch (Exception ex)
            {
                _exception = ex;
            }
        }

        [When(@"I delete the customer")]
        public async Task WhenIDeleteTheCustomer()
        {
            var mediator = _serviceProvider.GetRequiredService<IMediator>();
            var customerId = _scenarioContext.Get<Guid>("CustomerId");
            try
            {
                await mediator.Send(new DeleteCustomerCommand(customerId));
                _exception = null;
            }
            catch (Exception ex)
            {
                _exception = ex;
            }
        }

        [Then(@"the customer is saved successfully")]
        public void ThenTheCustomerIsSavedSuccessfully()
        {
            Assert.Null(_exception, $"Exception occurred: {_exception?.Message}");
            Assert.NotEqual(Guid.Empty, _customerId);
        }

        [Then(@"I receive a list of customers")]
        public void ThenIReceiveAListOfCustomers()
        {
            Assert.Null(_exception, $"Exception occurred: {_exception?.Message}");
            Assert.NotNull(_customers);
            Assert.Greater(_customers.Count, 0);
        }

        [Then(@"the customer is updated successfully")]
        public async Task ThenTheCustomerIsUpdatedSuccessfully()
        {
            Assert.Null(_exception, $"Exception occurred: {_exception?.Message}");
            var mediator = _serviceProvider.GetRequiredService<IMediator>();
            var customerId = _scenarioContext.Get<Guid>("CustomerId");
            var customer = await mediator.Send(new GetCustomerByIdQuery(customerId));
            Assert.AreEqual("Updated", customer.LastName);
        }

        [Then(@"the customer is deleted successfully")]
        public async Task ThenTheCustomerIsDeletedSuccessfully()
        {
            Assert.Null(_exception, $"Exception occurred: {_exception?.Message}");
            var mediator = _serviceProvider.GetRequiredService<IMediator>();
            var customerId = _scenarioContext.Get<Guid>("CustomerId");
            try
            {
                await mediator.Send(new GetCustomerByIdQuery(customerId));
                Assert.Fail("Customer should not exist");
            }
            catch(Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}
