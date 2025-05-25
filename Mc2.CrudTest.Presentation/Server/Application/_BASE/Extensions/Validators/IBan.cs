using FluentValidation;
using IbanNet;

namespace Mc2.CrudTest.Presentation.Server.Application._BASE.Extensions.Validators;

public static class IBanValidator
{
    public static IRuleBuilderOptions<T, string?> IBan<T>(this IRuleBuilder<T, string?> ruleBuilder)
    {
        return ruleBuilder.Must(IsValidIBand)
            .WithMessage("Invalid bank account number");
    }

    private static bool IsValidIBand(string? iban)
    {
        if (string.IsNullOrWhiteSpace(iban))
            return false;

        var validator = new IbanValidator();
        ValidationResult validationResult = validator.Validate(iban);
        return validationResult.IsValid;
    }
}