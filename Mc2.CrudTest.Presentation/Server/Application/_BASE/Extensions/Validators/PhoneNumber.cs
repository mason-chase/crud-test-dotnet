using FluentValidation;
using PhoneNumbers;

namespace Mc2.CrudTest.Presentation.Server.Application._BASE.Extensions.Validators;

public static class PhoneNumberValidator
{
    public static IRuleBuilderOptions<T, string?> PhoneNumber<T>(this IRuleBuilder<T, string?> ruleBuilder)
    {
        return ruleBuilder.Must(IsValidPhoneNumber)
            .WithMessage("Invalid phone number format");
    }

    private static bool IsValidPhoneNumber(string? phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            return false;

        try
        {
            var phoneNumUtil = PhoneNumberUtil.GetInstance();
            var parsedNumber = phoneNumUtil.Parse(phoneNumber, "US");
            return phoneNumUtil.IsValidNumber(parsedNumber);

        }
        catch (NumberParseException)
        {
            return false;
        }
    }
}