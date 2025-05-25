using FluentValidation.Results;
using FluentValidation;

namespace Mc2.CrudTest.Presentation.Server.Application._BASE.Interceptors;

public class ValidationFilter<T>(IValidator<T> validator) : IEndpointFilter where T : class
{
    private readonly IValidator<T> _validator = validator;

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext efiContext,
        EndpointFilterDelegate next)
    {
        var arg = efiContext.GetArgument<T>(0);

        ValidationResult validationResult = await _validator.ValidateAsync(arg);

        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        return await next(efiContext);
    }
}