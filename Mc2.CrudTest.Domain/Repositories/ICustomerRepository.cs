using Mc2.CrudTest.Domain.Entities;

namespace Mc2.CrudTest.Domain.Repositories;

/// <summary>
/// Repository interface for Customer entity operations.
/// Defines contracts for CRUD operations and specialized queries.
/// </summary>
public interface ICustomerRepository
{
    /// <summary>
    /// Adds a new customer to the repository.
    /// </summary>
    /// <param name="customer">The customer to add.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task AddAsync(Customer customer, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing customer in the repository.
    /// </summary>
    /// <param name="customer">The customer to update.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpdateAsync(Customer customer, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a customer from the repository.
    /// </summary>
    /// <param name="customerId">The ID of the customer to delete.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task DeleteAsync(Guid customerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a customer by ID.
    /// </summary>
    /// <param name="customerId">The ID of the customer to retrieve.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The customer if found; otherwise, null.</returns>
    Task<Customer?> GetByIdAsync(Guid customerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all customers.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of all customers.</returns>
    Task<IList<Customer>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a customer with the given email exists.
    /// </summary>
    /// <param name="email">The email to check.</param>
    /// <param name="excludeCustomerId">Optional customer ID to exclude from the check (useful for updates).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True if a customer with the email exists; otherwise, false.</returns>
    Task<bool> EmailExistsAsync(string email, Guid? excludeCustomerId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a customer with the given first name, last name, and date of birth exists.
    /// </summary>
    /// <param name="firstName">The first name to check.</param>
    /// <param name="lastName">The last name to check.</param>
    /// <param name="dateOfBirth">The date of birth to check.</param>
    /// <param name="excludeCustomerId">Optional customer ID to exclude from the check (useful for updates).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True if a customer with the given details exists; otherwise, false.</returns>
    Task<bool> CustomerExistsAsync(
        string firstName,
        string lastName,
        DateTime dateOfBirth,
        Guid? excludeCustomerId = null,
        CancellationToken cancellationToken = default);
}
