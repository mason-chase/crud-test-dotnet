namespace Bank.Domain.Customers;

public class Customer
{
    private int Id { get; set; }
    private string FirstName { get; set; }
    private string LastName { get; set; }
    private DateTime DateOfBirth { get; set; }
    private string PhoneNumber { get; set; }
    private string Email { get; set; }
    private string BankAccountNumber { get; set; }

    private Customer() { }

    private Customer(string firstName,
                    string lastName,
                    DateTime dateOfBirth,
                    string phoneNumber,
                    string email,
                    string bankAccount)
    {
        FirstName = firstName;
        LastName = lastName;
        DateOfBirth = dateOfBirth;
        PhoneNumber = phoneNumber;
        Email = email;
        BankAccountNumber = bankAccount;
    }
    public static Customer create(string firstName,
                            string lastName,
                            DateTime dateOfBirth,
                            string phoneNumber,
                            string email,
                            string bankAccount)
       => new Customer(firstName, lastName, dateOfBirth, phoneNumber, email, bankAccount);
}







