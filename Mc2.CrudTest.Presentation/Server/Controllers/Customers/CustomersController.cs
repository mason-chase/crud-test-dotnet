using Bank.Application.Customers.Commands.Create;
using Bank.Application.Customers.Commands.Delete;
using Bank.Application.Customers.Commands.Update;
using Bank.Application.Customers.Queries.GetAll;
using Bank.Application.Customers.Queries.GetById;
using Mc2.CrudTest.Presentation.Shared;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Mc2.CrudTest.Presentation.Server.Controllers.Customers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ISender _sender;

        public CustomersController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCustomerRequest request,
                                                           CancellationToken cancellationToken)
        {
            try
            {
                var command = new CreateCustomerCommand(request.FirstName, request.LastName,
                                                    request.DateOfBirth, request.PhoneNumber,
                                                    request.Email, request.BankAccountNumber);

                var result = await _sender.Send(command, cancellationToken);

                return Ok(result);
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("IX_Customers_Email") ?? false)
            {
                return BadRequest(Result<string>.Failure("Email must be unique."));
            }
            catch (Exception ex)
            {
                return BadRequest(Result<string>.Failure(ex.Message));
            }
        }

      
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute]int id, [FromBody] UpdateCustomerRequest request,
                                                           CancellationToken cancellationToken)
        {
            try
            {
                var command = new UpdateCustomerCommand(id ,request.FirstName, request.LastName,
                                                    request.DateOfBirth, request.PhoneNumber,
                                                    request.Email, request.BankAccountNumber);

                var result = await _sender.Send(command, cancellationToken);

                return Ok(result);
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("IX_Customers_Email") ?? false)
            {
                return BadRequest(Result<string>.Failure("Email must be unique."));
            }

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id,
                                                 CancellationToken cancellationToken)
        {
                var command = new DeletCustomerCommand(id);

                var result = await _sender.Send(command, cancellationToken);

                return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new GetByIdQuery(id), cancellationToken);

            if (!result.IsSuccess)
            {
                return NotFound(result);
            }

            return Ok(result.Value);
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new GetAllQuery(), cancellationToken);

            if (!result.IsSuccess)
            {
                return NotFound(result);
            }

            return Ok(result.Value);
        }
    }
}
