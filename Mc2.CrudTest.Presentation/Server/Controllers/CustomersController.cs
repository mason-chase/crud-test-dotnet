using MediatR;
using Microsoft.AspNetCore.Mvc;
using Mc2.CrudTest.Application.Commands;
using Mc2.CrudTest.Application.DTOs;
using Mc2.CrudTest.Application.Queries;
using Mc2.CrudTest.Domain.Exceptions;

namespace Mc2.CrudTest.Presentation.Server.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class CustomersController : ControllerBase
	{
		private readonly IMediator _mediator;
		private readonly ILogger<CustomersController> _logger;

		public CustomersController(IMediator mediator, ILogger<CustomersController> logger)
		{
			_mediator = mediator;
			_logger = logger;
		}

		/// <summary>
		/// Get all customers.
		/// </summary>
		/// <param name="cancellationToken">The cancellation token.</param>
		/// <returns>A list of all customers.</returns>
		[HttpGet]
		public async Task<ActionResult<IList<CustomerDto>>> GetAll(CancellationToken cancellationToken)
		{
			try
			{
				var customers = await _mediator.Send(new GetAllCustomersQuery(), cancellationToken);
				return Ok(customers);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error getting all customers");
				return StatusCode(500, new { error = "An error occurred while retrieving customers." });
			}
		}

		/// <summary>
		/// Get a customer by ID.
		/// </summary>
		/// <param name="id">The customer ID.</param>
		/// <param name="cancellationToken">The cancellation token.</param>
		/// <returns>The customer if found; otherwise, 404 Not Found.</returns>
		[HttpGet("{id}")]
		public async Task<ActionResult<CustomerDto>> GetById(Guid id, CancellationToken cancellationToken)
		{
			try
			{
				var customer = await _mediator.Send(new GetCustomerByIdQuery(id), cancellationToken);
				return Ok(customer);
			}
			catch (CustomerNotFoundException ex)
			{
				_logger.LogWarning(ex, "Customer not found {CustomerId}", id);
				return NotFound(new { error = ex.Message });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error getting customer {CustomerId}", id);
				return StatusCode(500, new { error = "An error occurred while retrieving the customer." });
			}
		}

		/// <summary>
		/// Create a new customer.
		/// </summary>
		/// <param name="dto">The customer data.</param>
		/// <param name="cancellationToken">The cancellation token.</param>
		/// <returns>The created customer with 201 Created status.</returns>
		[HttpPost]
		public async Task<ActionResult<CustomerDto>> Create([FromBody] CreateCustomerDto dto, CancellationToken cancellationToken)
		{
			try
			{
				var customer = await _mediator.Send(new CreateCustomerCommand(dto), cancellationToken);
				return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
			}
			catch (FluentValidation.ValidationException ex)
			{
				_logger.LogWarning(ex, "Validation error creating customer");
				var errors = ex.Errors.GroupBy(e => e.PropertyName)
				    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
				return BadRequest(new { errors });
			}
			catch (DuplicateEmailException ex)
			{
				_logger.LogWarning(ex, "Duplicate email attempt");
				return BadRequest(new { error = ex.Message });
			}
			catch (DuplicateCustomerException ex)
			{
				_logger.LogWarning(ex, "Duplicate customer attempt");
				return BadRequest(new { error = ex.Message });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error creating customer");
				return StatusCode(500, new { error = "An error occurred while creating the customer." });
			}
		}

		/// <summary>
		/// Update an existing customer.
		/// </summary>
		/// <param name="id">The customer ID.</param>
		/// <param name="dto">The updated customer data.</param>
		/// <param name="cancellationToken">The cancellation token.</param>
		/// <returns>The updated customer, or 404 if not found.</returns>
		[HttpPut("{id}")]
		public async Task<ActionResult<CustomerDto>> Update(Guid id, [FromBody] UpdateCustomerDto dto, CancellationToken cancellationToken)
		{
			if (id != dto.Id)
			{
				return BadRequest(new { error = "Customer ID in URL does not match the ID in the request body." });
			}

			try
			{
				var customer = await _mediator.Send(new UpdateCustomerCommand(dto), cancellationToken);
				return Ok(customer);
			}
			catch (FluentValidation.ValidationException ex)
			{
				_logger.LogWarning(ex, "Validation error updating customer {CustomerId}", id);
				var errors = ex.Errors.GroupBy(e => e.PropertyName)
				    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
				return BadRequest(new { errors });
			}
			catch (CustomerNotFoundException ex)
			{
				_logger.LogWarning(ex, "Customer not found for update {CustomerId}", id);
				return NotFound(new { error = ex.Message });
			}
			catch (DuplicateEmailException ex)
			{
				_logger.LogWarning(ex, "Duplicate email attempt on update");
				return BadRequest(new { error = ex.Message });
			}
			catch (DuplicateCustomerException ex)
			{
				_logger.LogWarning(ex, "Duplicate customer attempt on update");
				return BadRequest(new { error = ex.Message });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error updating customer {CustomerId}", id);
				return StatusCode(500, new { error = "An error occurred while updating the customer." });
			}
		}

		/// <summary>
		/// Delete a customer.
		/// </summary>
		/// <param name="id">The customer ID.</param>
		/// <param name="cancellationToken">The cancellation token.</param>
		/// <returns>204 No Content if successful, or 404 if not found.</returns>
		[HttpDelete("{id}")]
		public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
		{
			try
			{
				await _mediator.Send(new DeleteCustomerCommand(id), cancellationToken);
				return NoContent();
			}
			catch (CustomerNotFoundException ex)
			{
				_logger.LogWarning(ex, "Customer not found for deletion {CustomerId}", id);
				return NotFound(new { error = ex.Message });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error deleting customer {CustomerId}", id);
				return StatusCode(500, new { error = "An error occurred while deleting the customer." });
			}
		}
	}
}
