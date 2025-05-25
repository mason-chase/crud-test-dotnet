using Mc2.CrudTest.Presentation.Server.Domain.Customers.Entities;
using Mc2.CrudTest.Presentation.Server.Domain.Customers.Repositories;
using Mc2.CrudTest.Presentation.Server.Infrastructure._BASE.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Mc2.CrudTest.Presentation.Server.Infrastructure.Customers;

public class CustomerRepository(AppDbContext dbContext) : ICustomerRepository
{
    private readonly AppDbContext _dbContext = dbContext;

    public async Task<IEnumerable<Customer>> ListAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Customers.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<Customer?> FindByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _dbContext.Customers.FindAsync([id], cancellationToken);
    }

    public async Task AddAsync(Customer customer, CancellationToken cancellationToken)
    {
        await _dbContext.Customers.AddAsync(customer, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Customer customer, CancellationToken cancellationToken)
    {
        _dbContext.Customers.Update(customer);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(Customer customer, CancellationToken cancellationToken)
    {
        _dbContext.Customers.Remove(customer);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
