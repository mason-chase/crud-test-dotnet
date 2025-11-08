using Mc2.CrudTest.Presentation.Server.Application.Commands;
using Mc2.CrudTest.Presentation.Shared.Application.Handlers;
using Mc2.CrudTest.Presentation.Shared.Kernel.Results;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mc2.CrudTest.Presentation.Server.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly CreateCustomerHandler _createHandler;
        private readonly DeleteCustomerHandler _deleteHandler;
        private readonly GetCustomerByIdHandler _getByIdHandler;
        private readonly GetAllCustomersHandler _getAllHandler;

        public CustomerController(
            CreateCustomerHandler createHandler,
            DeleteCustomerHandler deleteHandler,
            GetCustomerByIdHandler getByIdHandler,
            GetAllCustomersHandler getAllHandler)
        {
            _createHandler = createHandler;
            _deleteHandler = deleteHandler;
            _getByIdHandler = getByIdHandler;
            _getAllHandler = getAllHandler;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCustomerCommand cmd)
        {
            var result = await _createHandler.Handle(cmd);

            if (result.IsSuccess)
                return Ok(new { success = true, customerId = result.Value });
            else
                return BadRequest(new { success = false, error = result.Error });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _getAllHandler.Handle();

            if (result != null && result.Any())
                return Ok(new { success = true, count = result.Count, data = result });
            else
                return NotFound(new { success = false, message = "No customers found" });
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var customer = await _getByIdHandler.Handle(id);

            if (customer == null)
                return NotFound(new { success = false, message = "Customer not found" });

            return Ok(new { success = true, data = customer });
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var cmd = new DeleteCustomerCommand(id);
            var result = await _deleteHandler.Handle(cmd);

            if (!result.IsSuccess)
                return BadRequest(new { success = false, error = result.Error });

            return Ok(new { success = true, message = "Customer deleted successfully", customerId = id });
        }
    }
}
