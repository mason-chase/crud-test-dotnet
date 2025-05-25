using IbanNet;
using IbanNet.Registry;
using Mc2.CrudTest.Presentation.Server.Domain._BASE;

namespace Mc2.CrudTest.Presentation.Server.Domain.Customers.ValueObjects;

public class BankAccountNumber : ValueObject<string>
{
    public override string Value { get; protected set; }

    private BankAccountNumber(string value)
    {
        Value = value;
    }

    // trusted source factory method 
    public static BankAccountNumber FromDomain(string value)
    {
        return new BankAccountNumber(value);
    }

    public static BankAccountNumber FromRaw(string value)
    {
        var parser = new IbanParser(IbanRegistry.Default);
        bool success = parser.TryParse(value, out Iban? iban);
        if (!success) throw new DomainException("Invalid bank account number");

        var ibanValue = iban!.ToString(IbanFormat.Electronic);

        return new BankAccountNumber(ibanValue);
    }

    public override string ToString() => Value;
}