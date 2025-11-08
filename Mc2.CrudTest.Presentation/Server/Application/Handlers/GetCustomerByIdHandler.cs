using Mc2.CrudTest.Presentation.Shared.Kernel.Entities;
using Mc2.CrudTest.Presentation.Shared.Kernel.Repositories;

namespace Mc2.CrudTest.Presentation.Shared.Application.Handlers
{
    public class GetCustomerByIdHandler
    {
        private readonly ICustomerRepository _repo;

        public GetCustomerByIdHandler(ICustomerRepository repo)
        {
            _repo = repo;
        }

        public async Task<Customer?> Handle(Guid id)
        {
            return await _repo.GetByIdAsync(id);
        }
    }
}
