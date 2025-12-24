using TechTalk.SpecFlow;
using TechTalk.SpecFlow.Assist;
using FluentAssertions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Mc2.CrudTest.Application.Commands;
using Mc2.CrudTest.Application.DTOs;
using Mc2.CrudTest.Application.Queries;
using Mc2.CrudTest.Infrastructure.Data;
using Mc2.CrudTest.Infrastructure;
using Mc2.CrudTest.Application;
using Microsoft.Extensions.DependencyInjection;

namespace Mc2.CrudTest.AcceptanceTests.Steps;

[Binding]
public class CustomerManagerSteps
{
	private readonly ScenarioContext _context;
	private IMediator _mediator;
	private CrudTestDbContext _dbContext;
	private CustomerDto _currentCustomer;
	private List<CustomerDto> _customerList;
	private Exception _lastException;
	private Guid _customerId;

	public CustomerManagerSteps(ScenarioContext context)
	{
		_context = context;
		InitializeServices();
	}

	private void InitializeServices()
	{
		var services = new ServiceCollection();

		// Add application services
		services.AddApplicationServices();

		// Add infrastructure services for testing (in-memory database)
		services.AddInfrastructureServicesForTesting();

		var serviceProvider = services.BuildServiceProvider();
		_mediator = serviceProvider.GetRequiredService<IMediator>();
		_dbContext = serviceProvider.GetRequiredService<CrudTestDbContext>();

		// Initialize database
		_dbContext.Database.EnsureCreated();

		// Clear any existing data
		_dbContext.Customers.RemoveRange(_dbContext.Customers);
		_dbContext.SaveChanges();

		// Reset exception
		_lastException = null;
	}

	[Given("the customer database is empty")]
	public void GivenTheCustomerDatabaseIsEmpty()
	{
		_dbContext.Customers.RemoveRange(_dbContext.Customers);
		_dbContext.SaveChanges();
	}

	[When("the operator creates a customer with the following details")]
	public async Task WhenTheOperatorCreatesACustomerWithTheFollowingDetails(Table table)
	{
		try
		{
			var dto = new CreateCustomerDto();
			// Map table row to DTO (single row with multiple columns)
			var row = table.Rows.First();

			if (row.ContainsKey("FirstName")) dto.FirstName = row["FirstName"];
			if (row.ContainsKey("LastName")) dto.LastName = row["LastName"];
			if (row.ContainsKey("DateOfBirth")) dto.DateOfBirth = DateTime.Parse(row["DateOfBirth"]);
			if (row.ContainsKey("PhoneNumber")) dto.PhoneNumber = row["PhoneNumber"];
			if (row.ContainsKey("Email")) dto.Email = row["Email"];
			if (row.ContainsKey("BankAccountNumber")) dto.BankAccountNumber = row["BankAccountNumber"];

			_currentCustomer = await _mediator.Send(new CreateCustomerCommand(dto));
			_customerId = _currentCustomer.Id;
		}
		catch (Exception ex)
		{
			_lastException = ex;
		}
	}

	[Then("the customer should be created successfully with a unique ID")]
	public void ThenTheCustomerShouldBeCreatedSuccessfullyWithAUniqueID()
	{
		_lastException.Should().BeNull("Customer should be created without errors");
		_currentCustomer.Should().NotBeNull("Customer should be returned");
		_currentCustomer.Id.Should().NotBe(Guid.Empty, "Customer ID should be assigned");
	}

	[Then("the customer should be retrievable from the database")]
	public async Task ThenTheCustomerShouldBeRetrievableFromTheDatabase()
	{
		var customer = await _mediator.Send(new GetCustomerByIdQuery(_customerId));
		customer.Should().NotBeNull("Customer should exist in database");
		customer.Id.Should().Be(_customerId, "Retrieved customer should have same ID");
	}

	[Given("a customer with email '(.*)' already exists")]
	public async Task GivenACustomerWithEmailAlreadyExists(string email)
	{
		try
		{
			var dto = new CreateCustomerDto
			{
				FirstName = "Existing",
				LastName = "Customer",
				DateOfBirth = DateTime.Parse("1990-01-01"),
				PhoneNumber = "09121234567",
				Email = email,
				BankAccountNumber = "IR1234567890123456789012"
			};

			_currentCustomer = await _mediator.Send(new CreateCustomerCommand(dto));
		}
		catch (Exception ex)
		{
			// Store exception if occurs
			_lastException = ex;
		}
	}

	[Then("the creation should fail with error containing '(.*)'")]
	public void ThenTheCreationShouldFailWithErrorContaining(string errorText)
	{
		_lastException.Should().NotBeNull("Operation should have failed");
		_lastException.Message.Should().Contain(errorText, "Error message should contain expected text");
	}

	[Given("a customer '(.*)' '(.*)' with birthdate '(.*)' already exists")]
	public async Task GivenACustomerWithBirthdateAlreadyExists(string firstName, string lastName, string dateOfBirth)
	{
		var dto = new CreateCustomerDto
		{
			FirstName = firstName,
			LastName = lastName,
			DateOfBirth = DateTime.Parse(dateOfBirth),
			PhoneNumber = "09121234567",
			Email = $"{firstName.ToLower()}.{lastName.ToLower()}@example.com",
			BankAccountNumber = "IR1234567890123456789012"
		};

		_currentCustomer = await _mediator.Send(new CreateCustomerCommand(dto));
	}

	[When("the operator tries to create a customer with invalid mobile number '(.*)'")]
	public async Task WhenTheOperatorTriesToCreateACustomerWithInvalidMobileNumber(string phoneNumber)
	{
		try
		{
			var dto = new CreateCustomerDto
			{
				FirstName = "Test",
				LastName = "User",
				DateOfBirth = DateTime.Parse("1990-01-01"),
				PhoneNumber = phoneNumber,
				Email = "test@example.com",
				BankAccountNumber = "IR1234567890123456789012"
			};

			_currentCustomer = await _mediator.Send(new CreateCustomerCommand(dto));
		}
		catch (Exception ex)
		{
			_lastException = ex;
		}
	}

	[Then("the creation should fail with validation error")]
	public void ThenTheCreationShouldFailWithValidationError()
	{
		_lastException.Should().NotBeNull("Operation should have failed with validation error");
		_lastException.Should().BeOfType<FluentValidation.ValidationException>("Should be validation exception");
	}

	[When("the operator tries to create a customer with invalid email '(.*)'")]
	public async Task WhenTheOperatorTriesToCreateACustomerWithInvalidEmail(string email)
	{
		try
		{
			var dto = new CreateCustomerDto
			{
				FirstName = "Test",
				LastName = "User",
				DateOfBirth = DateTime.Parse("1990-01-01"),
				PhoneNumber = "09121234567",
				Email = email,
				BankAccountNumber = "IR1234567890123456789012"
			};

			_currentCustomer = await _mediator.Send(new CreateCustomerCommand(dto));
		}
		catch (Exception ex)
		{
			_lastException = ex;
		}
	}

	[Given("the following customers exist in the database")]
	public async Task GivenTheFollowingCustomersExistInTheDatabase(Table table)
	{
		foreach (var row in table.Rows)
		{
			var dto = new CreateCustomerDto
			{
				FirstName = row["FirstName"],
				LastName = row["LastName"],
				DateOfBirth = DateTime.Parse(row["DateOfBirth"]),
				PhoneNumber = row["PhoneNumber"],
				Email = row["Email"],
				BankAccountNumber = row["BankAccountNumber"]
			};

			await _mediator.Send(new CreateCustomerCommand(dto));
		}
	}

	[When("the operator requests to list all customers")]
	public async Task WhenTheOperatorRequestsToListAllCustomers()
	{
		_customerList = (await _mediator.Send(new GetAllCustomersQuery())).ToList();
	}

	[Then("the operator should receive (\\d+) customers")]
	public void ThenTheOperatorShouldReceiveCustomers(int count)
	{
		_customerList.Should().HaveCount(count);
	}

	[Then("the first customer should have FirstName '(.*)'")]
	public void ThenTheFirstCustomerShouldHaveFirstName(string firstName)
	{
		_customerList.First().FirstName.Should().Be(firstName);
	}

	[Given("a customer '(.*)' '(.*)' with email '(.*)' exists with phone '(.*)' and account '(.*)'")]
	public async Task GivenACustomerExists(string firstName, string lastName, string email, string phone, string account)
	{
		var dto = new CreateCustomerDto
		{
			FirstName = firstName,
			LastName = lastName,
			DateOfBirth = DateTime.Parse("1990-01-01"),
			PhoneNumber = phone,
			Email = email,
			BankAccountNumber = account
		};

		_currentCustomer = await _mediator.Send(new CreateCustomerCommand(dto));
		_customerId = _currentCustomer.Id;
	}

	[When("the operator requests to get the customer by ID")]
	public async Task WhenTheOperatorRequestsToGetTheCustomerByID()
	{
		try
		{
			_currentCustomer = await _mediator.Send(new GetCustomerByIdQuery(_customerId));
		}
		catch (Exception ex)
		{
			_lastException = ex;
		}
	}

	[Then("the customer details should be returned")]
	public void ThenTheCustomerDetailsShouldBeReturned()
	{
		_currentCustomer.Should().NotBeNull("Customer details should be returned");
	}

	[Then("the returned customer should have FirstName '(.*)'")]
	public void ThenTheReturnedCustomerShouldHaveFirstName(string firstName)
	{
		_currentCustomer.FirstName.Should().Be(firstName);
	}

	[Then("the returned customer should have LastName '(.*)'")]
	public void ThenTheReturnedCustomerShouldHaveLastName(string lastName)
	{
		_currentCustomer.LastName.Should().Be(lastName);
	}

	[When("the operator updates the customer with the following details")]
	public async Task WhenTheOperatorUpdatesTheCustomerWithTheFollowingDetails(Table table)
	{
		try
		{
			var dto = new UpdateCustomerDto { Id = _customerId };
			var row = table.Rows.First();

			if (row.ContainsKey("FirstName")) dto.FirstName = row["FirstName"];
			if (row.ContainsKey("LastName")) dto.LastName = row["LastName"];
			if (row.ContainsKey("DateOfBirth")) dto.DateOfBirth = DateTime.Parse(row["DateOfBirth"]);
			if (row.ContainsKey("PhoneNumber")) dto.PhoneNumber = row["PhoneNumber"];
			if (row.ContainsKey("Email")) dto.Email = row["Email"];
			if (row.ContainsKey("BankAccountNumber")) dto.BankAccountNumber = row["BankAccountNumber"];

			_currentCustomer = await _mediator.Send(new UpdateCustomerCommand(dto));
		}
		catch (Exception ex)
		{
			_lastException = ex;
		}
	}

	[Then("the customer should be updated successfully")]
	public void ThenTheCustomerShouldBeUpdatedSuccessfully()
	{
		_lastException.Should().BeNull("Update should succeed");
		_currentCustomer.Should().NotBeNull("Updated customer should be returned");
	}

	[Then("the customer's email should now be '(.*)'")]
	public void ThenTheCustomerEmailShouldNowBe(string email)
	{
		_currentCustomer.Email.Should().Be(email);
	}

	[When("the operator deletes the customer")]
	public async Task WhenTheOperatorDeletesTheCustomer()
	{
		try
		{
			await _mediator.Send(new DeleteCustomerCommand(_customerId));
		}
		catch (Exception ex)
		{
			_lastException = ex;
		}
	}

	[Then("the customer should be deleted successfully")]
	public void ThenTheCustomerShouldBeDeletedSuccessfully()
	{
		_lastException.Should().BeNull("Delete should succeed");
	}

	[Then("the customer should not be retrievable from the database")]
	public async Task ThenTheCustomerShouldNotBeRetrievableFromTheDatabase()
	{
		var customer = await _dbContext.Customers.FirstOrDefaultAsync(c => c.Id == _customerId);
		customer.Should().BeNull("Deleted customer should not exist");
	}

	[When("the operator requests to get a customer with a non-existent ID")]
	public async Task WhenTheOperatorRequestsToGetACustomerWithNonExistentID()
	{
		try
		{
			var nonExistentId = Guid.NewGuid();
			_currentCustomer = await _mediator.Send(new GetCustomerByIdQuery(nonExistentId));
		}
		catch (Exception ex)
		{
			_lastException = ex;
		}
	}

	[Then("the request should fail with 404 Not Found error")]
	public void ThenTheRequestShouldFailWith404NotFoundError()
	{
		_lastException.Should().NotBeNull("Request should fail");
		_lastException.Message.ToLower().Should().Contain("not found");
	}
}
