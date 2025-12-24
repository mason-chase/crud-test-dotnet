namespace Mc2.CrudTest.Application.DTOs;

/// <summary>
/// Data Transfer Object for creating a new customer.
/// </summary>
public class CreateCustomerDto
{
	public string FirstName { get; set; } = string.Empty;
	public string LastName { get; set; } = string.Empty;
	public DateTime DateOfBirth { get; set; }
	public string PhoneNumber { get; set; } = string.Empty;
	public string Email { get; set; } = string.Empty;
	public string BankAccountNumber { get; set; } = string.Empty;
}

/// <summary>
/// Data Transfer Object for updating an existing customer.
/// </summary>
public class UpdateCustomerDto
{
	public Guid Id { get; set; }
	public string FirstName { get; set; } = string.Empty;
	public string LastName { get; set; } = string.Empty;
	public DateTime DateOfBirth { get; set; }
	public string PhoneNumber { get; set; } = string.Empty;
	public string Email { get; set; } = string.Empty;
	public string BankAccountNumber { get; set; } = string.Empty;
}

/// <summary>
/// Data Transfer Object for returning customer information.
/// </summary>
public class CustomerDto
{
	public Guid Id { get; set; }
	public string FirstName { get; set; } = string.Empty;
	public string LastName { get; set; } = string.Empty;
	public DateTime DateOfBirth { get; set; }
	public string PhoneNumber { get; set; } = string.Empty;
	public string Email { get; set; } = string.Empty;
	public string BankAccountNumber { get; set; } = string.Empty;
	public DateTime CreatedAt { get; set; }
	public DateTime? UpdatedAt { get; set; }
}
