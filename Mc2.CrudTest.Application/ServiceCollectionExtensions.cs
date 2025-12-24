using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Mc2.CrudTest.Application.Commands;
using Mc2.CrudTest.Application.DTOs;
using Mc2.CrudTest.Application.Validators;

namespace Mc2.CrudTest.Application;

/// <summary>
/// Extension methods for registering application services in the dependency injection container.
/// </summary>
public static class ServiceCollectionExtensions
{
	/// <summary>
	/// Adds application services to the dependency injection container.
	/// </summary>
	/// <param name="services">The service collection.</param>
	/// <returns>The service collection.</returns>
	public static IServiceCollection AddApplicationServices(this IServiceCollection services)
	{
		// Register MediatR for CQRS pattern
		services.AddMediatR(config => config.RegisterServicesFromAssembly(typeof(ServiceCollectionExtensions).Assembly));

		// Register FluentValidation validators for DTOs
		services.AddValidatorsFromAssemblyContaining<CreateCustomerDtoValidator>();
		services.AddValidatorsFromAssemblyContaining<UpdateCustomerDtoValidator>();

		// Register FluentValidation validators for Commands
		services.AddValidatorsFromAssemblyContaining<CreateCustomerCommandValidator>();
		services.AddValidatorsFromAssemblyContaining<UpdateCustomerCommandValidator>();

		// Optional: Add validation behavior for MediatR pipeline
		services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

		return services;
	}
}

/// <summary>
/// MediatR pipeline behavior for automatic validation of requests.
/// </summary>
/// <typeparam name="TRequest">The request type.</typeparam>
/// <typeparam name="TResponse">The response type.</typeparam>
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
	private readonly IEnumerable<IValidator<TRequest>> _validators;

	public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
	{
		_validators = validators;
	}

	public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
	{
		var context = new ValidationContext<TRequest>(request);

		var failures = new List<FluentValidation.Results.ValidationFailure>();
		foreach (var validator in _validators)
		{
			var result = await validator.ValidateAsync(context, cancellationToken);
			failures.AddRange(result.Errors);
		}

		if (failures.Any())
		{
			throw new ValidationException(failures);
		}

		return await next();
	}
}
