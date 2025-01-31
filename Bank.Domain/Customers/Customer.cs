namespace Bank.Domain.Customers;

public class Customer
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public string BankAccountNumber { get; set; }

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

    public void Update(string firstName,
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
}







