using Mc2.CrudTest.Presentation.Shared.Kernel.Entities;
using Mc2.CrudTest.Presentation.Shared.Kernel.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc2.CrudTest.Presentation.Shared.Application.Handlers
{
    public class GetAllCustomersHandler
    {
        private readonly ICustomerRepository _repo;

        public GetAllCustomersHandler(ICustomerRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Customer>> Handle()
        {
            return await _repo.GetAllAsync();
        }
    }
}
