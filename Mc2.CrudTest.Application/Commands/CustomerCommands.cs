using MediatR;
using Mc2.CrudTest.Application.DTOs;
using Mc2.CrudTest.Domain.Repositories;
using Mc2.CrudTest.Domain.Entities;
using Mc2.CrudTest.Domain.Exceptions;

namespace Mc2.CrudTest.Application.Commands;

/// <summary>
/// Command to create a new customer.
/// </summary>
public record CreateCustomerCommand(CreateCustomerDto Dto) : IRequest<CustomerDto>;

/// <summary>
/// Handler for CreateCustomerCommand using MediatR.
/// </summary>
public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, CustomerDto>
{
    private readonly ICustomerRepository _repository;

    public CreateCustomerCommandHandler(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<CustomerDto> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        // Check for duplicate email
        if (await _repository.EmailExistsAsync(request.Dto.Email, cancellationToken: cancellationToken))
        {
            throw new DuplicateEmailException(request.Dto.Email);
        }

        // Check for duplicate customer (FirstName, LastName, DateOfBirth)
        if (await _repository.CustomerExistsAsync(
            request.Dto.FirstName,
            request.Dto.LastName,
            request.Dto.DateOfBirth,
            cancellationToken: cancellationToken))
        {
            throw new DuplicateCustomerException(
                request.Dto.FirstName,
                request.Dto.LastName,
                request.Dto.DateOfBirth);
        }

        // Create the customer
        var customer = Customer.Create(
            request.Dto.FirstName,
            request.Dto.LastName,
            request.Dto.DateOfBirth,
            request.Dto.PhoneNumber,
            request.Dto.Email,
            request.Dto.BankAccountNumber);

        await _repository.AddAsync(customer, cancellationToken);

        return new CustomerDto
        {
            Id = customer.Id,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            DateOfBirth = customer.DateOfBirth,
            PhoneNumber = customer.PhoneNumber,
            Email = customer.Email,
            BankAccountNumber = customer.BankAccountNumber,
            CreatedAt = customer.CreatedAt,
            UpdatedAt = customer.UpdatedAt
        };
    }
}

/// <summary>
/// Command to update an existing customer.
/// </summary>
public record UpdateCustomerCommand(UpdateCustomerDto Dto) : IRequest<CustomerDto>;

/// <summary>
/// Handler for UpdateCustomerCommand using MediatR.
/// </summary>
public class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerCommand, CustomerDto>
{
    private readonly ICustomerRepository _repository;

    public UpdateCustomerCommandHandler(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<CustomerDto> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        // Get the existing customer
        var customer = await _repository.GetByIdAsync(request.Dto.Id, cancellationToken);
        if (customer == null)
        {
            throw new CustomerNotFoundException(request.Dto.Id);
        }

        // Check for duplicate email (excluding current customer)
        if (customer.Email != request.Dto.Email &&
            await _repository.EmailExistsAsync(request.Dto.Email, request.Dto.Id, cancellationToken))
        {
            throw new DuplicateEmailException(request.Dto.Email);
        }

        // Check for duplicate customer (FirstName, LastName, DateOfBirth) excluding current customer
        if (!(customer.FirstName == request.Dto.FirstName &&
              customer.LastName == request.Dto.LastName &&
              customer.DateOfBirth == request.Dto.DateOfBirth) &&
            await _repository.CustomerExistsAsync(
                request.Dto.FirstName,
                request.Dto.LastName,
                request.Dto.DateOfBirth,
                request.Dto.Id,
                cancellationToken))
        {
            throw new DuplicateCustomerException(
                request.Dto.FirstName,
                request.Dto.LastName,
                request.Dto.DateOfBirth);
        }

        // Update the customer
        customer.Update(
            request.Dto.FirstName,
            request.Dto.LastName,
            request.Dto.DateOfBirth,
            request.Dto.PhoneNumber,
            request.Dto.Email,
            request.Dto.BankAccountNumber);

        await _repository.UpdateAsync(customer, cancellationToken);

        return new CustomerDto
        {
            Id = customer.Id,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            DateOfBirth = customer.DateOfBirth,
            PhoneNumber = customer.PhoneNumber,
            Email = customer.Email,
            BankAccountNumber = customer.BankAccountNumber,
            CreatedAt = customer.CreatedAt,
            UpdatedAt = customer.UpdatedAt
        };
    }
}

/// <summary>
/// Command to delete a customer.
/// </summary>
public record DeleteCustomerCommand(Guid CustomerId) : IRequest;

/// <summary>
/// Handler for DeleteCustomerCommand using MediatR.
/// </summary>
public class DeleteCustomerCommandHandler : IRequestHandler<DeleteCustomerCommand>
{
    private readonly ICustomerRepository _repository;

    public DeleteCustomerCommandHandler(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        // Verify customer exists
        var customer = await _repository.GetByIdAsync(request.CustomerId, cancellationToken);
        if (customer == null)
        {
            throw new CustomerNotFoundException(request.CustomerId);
        }

        await _repository.DeleteAsync(request.CustomerId, cancellationToken);
    }
}
