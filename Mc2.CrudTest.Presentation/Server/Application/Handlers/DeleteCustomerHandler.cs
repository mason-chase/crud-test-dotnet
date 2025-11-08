using System;
using System.Threading.Tasks;
using Mc2.CrudTest.Presentation.Server.Application.Commands;
using Mc2.CrudTest.Presentation.Shared.Kernel.Repositories;
using Mc2.CrudTest.Presentation.Shared.Kernel.Results;

namespace Mc2.CrudTest.Presentation.Shared.Application.Handlers
{
    public class DeleteCustomerHandler
    {
        private readonly ICustomerRepository _repo;

        public DeleteCustomerHandler(ICustomerRepository repo)
        {
            _repo = repo;
        }

        public async Task<Result> Handle(DeleteCustomerCommand cmd)
        {
            var customer = await _repo.GetByIdAsync(cmd.CustomerId);
            if (customer == null)
                return Result.Fail("Customer not found");

            await _repo.DeleteAsync(customer);

            return Result.Ok();
        }
    }
}
