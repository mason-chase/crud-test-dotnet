using Bank.Domain.Customers;

namespace Mc2.CrudTest.AcceptanceTests.Hooks;

public class MockCustomerRepository : ICustomerRepository
{
    public void AddAsync(Customer customer)
    {
        throw new NotImplementedException();
    }

    public void DeleteAsync(Customer customer)
    {
        throw new NotImplementedException();
    }

    public bool FindByFilterasync(int? id,string firstName, string lastName, DateTime dateOfBirth)
    {
        throw new NotImplementedException();
    }

    public Task<Customer> FindByIdAsyn(int id)
    {
        throw new NotImplementedException();
    }

    public IQueryable<Customer> GetAllasync()
    {
        throw new NotImplementedException();
    }

    public void UpdateAsync(Customer customer)
    {
        throw new NotImplementedException();
    }
}
