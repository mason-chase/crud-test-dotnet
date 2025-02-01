using Bank.DBContext;
using Bank.Domain.Customers;
using Microsoft.EntityFrameworkCore;

namespace Bank.Infrastructure.Customers;

public class CustomerRepository : ICustomerRepository
{
    private readonly ApplicationDbContext _context;

    public CustomerRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public void AddAsync(Customer customer)
    {
        _context.AddAsync(customer);
        _context.SaveChanges();
    }

    public void DeleteAsync(Customer customer)
    {
        _context.Remove(customer);
        _context.SaveChanges();
    }

    public IQueryable<Customer> GetAllasync()
    {
       return _context.Customers.AsQueryable().AsNoTracking();
    }

    public bool FindByFilterasync(int? id, string firstName, string lastName, DateTime dateOfBirth)
    {
       return _context.Customers
                       .Any(c => c.FirstName == firstName &&
                             c.LastName == lastName &&
                             c.Id != id &&
                             c.DateOfBirth.Date.Date == dateOfBirth.Date.Date);
    }

    public void UpdateAsync(Customer customer)
    {
        _context.Customers.Update(customer);
        _context.SaveChanges();
    }

    public async Task<Customer> FindByIdAsyn(int id)
    {
        return await _context.Customers.FindAsync(id);
    }
}
