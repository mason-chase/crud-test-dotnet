using Bank.Application.Customers.Commands.Create;
using MediatR;
using Microsoft.AspNetCore.Mvc;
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
            var command = new CreateCustomerCommand(request.FirstName, request.LastName,
                                                    request.DateOfBirth, request.PhoneNumber,
                                                    request.Email, request.BankAccountNumber);

            var result = await _sender.Send(command, cancellationToken);

            if (result == null)
            {
                return NotFound(result);
            }

            return Ok(result);
        }
    }
}
