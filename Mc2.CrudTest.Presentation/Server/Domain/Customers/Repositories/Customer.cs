using Mc2.CrudTest.Presentation.Server.Domain.Customers.Entities;

namespace Mc2.CrudTest.Presentation.Server.Domain.Customers.Repositories;

public interface ICustomerRepository
{
    Task<IEnumerable<Customer>> ListAsync(CancellationToken cancellationToken);
    Task<Customer?> FindByIdAsync(int id, CancellationToken cancellationToken);
    Task AddAsync(Customer customer, CancellationToken cancellationToken);
    Task UpdateAsync(Customer customer, CancellationToken cancellationToken);
    Task RemoveAsync(Customer customer, CancellationToken cancellationToken);
}