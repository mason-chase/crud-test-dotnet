using Mc2.CrudTest.Presentation.Shared.Kernel.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc2.CrudTest.Presentation.Shared.Kernel.Repositories
{
    public interface ICustomerRepository
    {
        Task AddAsync(Customer customer);
        Task<bool> ExistsByNameAndDobAsync(string firstName, string lastName, DateTime dob);
        Task<bool> ExistsByEmailAsync(string email);
        Task<List<Customer>> GetAllAsync();
        Task<Customer?> GetByIdAsync(Guid id);
        Task DeleteAsync(Customer customer);
    }
}
