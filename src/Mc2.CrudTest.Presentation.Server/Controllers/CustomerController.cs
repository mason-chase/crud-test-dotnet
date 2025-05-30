using FluentValidation;
using Mc2.CrudTest.Application.Common.Exceptions;
using Mc2.CrudTest.Application.Customers.Commands.CreateCustomer;
using Mc2.CrudTest.Application.Customers.Commands.DeleteCustomer;
using Mc2.CrudTest.Application.Customers.Commands.UpdateCustomer;
using Mc2.CrudTest.Application.Customers.DTOs;
using Mc2.CrudTest.Application.Customers.Queries.GetAllCustomers;
using Mc2.CrudTest.Application.Customers.Queries.GetCustomerByEmail;
using Mc2.CrudTest.Application.Customers.Queries.GetCustomerById;
using Mc2.CrudTest.Presentation.Server.Contracts.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Mc2.CrudTest.Presentation.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CustomerController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCustomerDto dto)
        {
            try
            {
                var command = new CreateCustomerCommand(dto.FirstName, dto.LastName, dto.Email, dto.PhoneNumber, dto.BankAccountNumber, dto.DateOfBirth);
                var result = await _mediator.Send(command);
                return CreatedAtAction(nameof(GetById), new { id = result }, null);
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { Errors = ex.Errors });
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCustomerDto dto)
        {
            if (id == Guid.Empty || id != dto.Id)
                return BadRequest();

            var command = new UpdateCustomerCommand(id, dto.FirstName, dto.LastName, dto.Email, dto.PhoneNumber, dto.BankAccountNumber, dto.DateOfBirth);

            try
            {
                await _mediator.Send(command);
                return NoContent();
            }
            catch (NotFoundException)
            {
                return NotFound();
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { Errors = ex.Errors });
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<CustomerDto>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllCustomersQuery());
            return Ok(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _mediator.Send(new DeleteCustomerCommand(id));
                return NoContent();
            }
            catch (NotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetCustomerByIdQuery(id));

            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("by-email")]
        public async Task<IActionResult> GetByEmail(string email)
        {
            var result = await _mediator.Send(new GetCustomerByEmailQuery(email));
            if (result == null) return NotFound();
            return Ok(result);
        }
    }
}