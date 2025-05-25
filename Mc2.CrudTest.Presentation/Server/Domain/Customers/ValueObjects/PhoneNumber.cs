using Mc2.CrudTest.Presentation.Server.Domain._BASE;
using UtilPhoneNumber = PhoneNumbers;

namespace Mc2.CrudTest.Presentation.Server.Domain.Customers.ValueObjects;

public class PhoneNumber : ValueObject<string>
{
    private static readonly UtilPhoneNumber.PhoneNumberUtil _phoneUtil = UtilPhoneNumber.PhoneNumberUtil.GetInstance();
    public override string Value { get; protected set; }

    private PhoneNumber(string value)
    {
        Value = value;
    }

    // trusted source factory method 
    public static PhoneNumber FromDomain(string value)
    {
        return new PhoneNumber(value);
    }

    public static PhoneNumber FromRaw(string value)
    {

        var number = _phoneUtil.Parse(value, "");
        if (!_phoneUtil.IsValidNumber(number))
            throw new DomainException("Invalid mobile phone number");

        return new PhoneNumber(value);
    }

    public override string ToString() => Value;
}