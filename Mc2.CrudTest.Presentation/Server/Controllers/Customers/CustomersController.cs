using Bank.Application.Customers.Commands.Create;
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

        }
    }
}
