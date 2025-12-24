namespace Mc2.CrudTest.Domain.Exceptions;

/// <summary>
/// Exception thrown when a customer is not found.
/// </summary>
public class CustomerNotFoundException : Exception
{
    public CustomerNotFoundException(Guid customerId)
        : base($"Customer with ID '{customerId}' was not found.")
    {
    }
}

/// <summary>
/// Exception thrown when a customer with duplicate information already exists.
/// </summary>
public class DuplicateCustomerException : Exception
{
    public DuplicateCustomerException(string firstName, string lastName, DateTime dateOfBirth)
        : base($"A customer with FirstName '{firstName}', LastName '{lastName}', and DateOfBirth '{dateOfBirth:yyyy-MM-dd}' already exists.")
    {
    }
}

/// <summary>
/// Exception thrown when an email is already in use.
/// </summary>
public class DuplicateEmailException : Exception
{
    public DuplicateEmailException(string email)
        : base($"An account with email '{email}' already exists.")
    {
    }
}
