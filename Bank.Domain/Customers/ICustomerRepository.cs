namespace Bank.Domain.Customers;

public interface ICustomerRepository
{
    void AddAsync(Customer customer);
    void DeleteAsync(Customer customer);
    Task<Customer> FindByIdAsyn(int id);
    void UpdateAsync(Customer customer);
    IQueryable<Customer> GetAllasync();
    bool FindByFilterasync(int? id, string firstName, string lastName, DateTime dateOfBirth);

}
