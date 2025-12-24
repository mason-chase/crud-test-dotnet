namespace Mc2.CrudTest.Domain.Entities;

/// <summary>
/// Customer entity representing a customer in the system.
/// Contains basic customer information including contact details and bank account information.
/// </summary>
public class Customer
{
    /// <summary>
    /// Gets the unique identifier for the customer.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Gets or sets the first name of the customer.
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the last name of the customer.
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the date of birth of the customer.
    /// </summary>
    public DateTime DateOfBirth { get; set; }

    /// <summary>
    /// Gets or sets the phone number of the customer (stored as string, optimized for storage).
    /// Only valid mobile numbers are accepted.
    /// </summary>
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the email address of the customer.
    /// Must be unique across all customers in the database.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the bank account number of the customer.
    /// </summary>
    public string BankAccountNumber { get; set; } = string.Empty;

    /// <summary>
    /// Gets the creation date of the customer record.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Gets the last modification date of the customer record.
    /// </summary>
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Customer"/> class.
    /// </summary>
    public Customer()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Factory method to create a new customer.
    /// </summary>
    /// <param name="firstName">The first name of the customer.</param>
    /// <param name="lastName">The last name of the customer.</param>
    /// <param name="dateOfBirth">The date of birth of the customer.</param>
    /// <param name="phoneNumber">The phone number of the customer.</param>
    /// <param name="email">The email address of the customer.</param>
    /// <param name="bankAccountNumber">The bank account number of the customer.</param>
    /// <returns>A new instance of the <see cref="Customer"/> class.</returns>
    public static Customer Create(
        string firstName,
        string lastName,
        DateTime dateOfBirth,
        string phoneNumber,
        string email,
        string bankAccountNumber)
    {
        return new Customer
        {
            FirstName = firstName,
            LastName = lastName,
            DateOfBirth = dateOfBirth,
            PhoneNumber = phoneNumber,
            Email = email,
            BankAccountNumber = bankAccountNumber
        };
    }

    /// <summary>
    /// Updates the customer information.
    /// </summary>
    /// <param name="firstName">The first name of the customer.</param>
    /// <param name="lastName">The last name of the customer.</param>
    /// <param name="dateOfBirth">The date of birth of the customer.</param>
    /// <param name="phoneNumber">The phone number of the customer.</param>
    /// <param name="email">The email address of the customer.</param>
    /// <param name="bankAccountNumber">The bank account number of the customer.</param>
    public void Update(
        string firstName,
        string lastName,
        DateTime dateOfBirth,
        string phoneNumber,
        string email,
        string bankAccountNumber)
    {
        FirstName = firstName;
        LastName = lastName;
        DateOfBirth = dateOfBirth;
        PhoneNumber = phoneNumber;
        Email = email;
        BankAccountNumber = bankAccountNumber;
        UpdatedAt = DateTime.UtcNow;
    }
}
