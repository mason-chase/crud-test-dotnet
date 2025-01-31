namespace Bank.Domain.Customers;

public interface ICustomerRepository
{
    void AddAsync(Customer customer);
    void DeleteAsync(Customer customer);

    void UpdateAsync(Customer customer);
    IQueryable<Customer> GetAllasync();

}
