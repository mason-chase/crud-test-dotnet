# Exception Handling Guide

This project implements a comprehensive exception handling strategy following clean architecture principles.

## 🏗️ Architecture

### 1. Custom Domain Exceptions
**Location**: `Mc2.CrudTest.Core.Domain/Exceptions/DomainException.cs`

Custom exception types for domain-specific errors:
- `DomainException` - Base class for all domain exceptions
- `ValidationException` - For validation errors (400 Bad Request)
- `DuplicateCustomerException` - For duplicate customer conflicts (409 Conflict)
- `CustomerNotFoundException` - For missing customer resources (404 Not Found)

### 2. Global Exception Handler Middleware
**Location**: `Mc2.CrudTest.Presentation/Server/Middleware/GlobalExceptionHandlerMiddleware.cs`

A centralized exception handler that:
- Catches all unhandled exceptions
- Maps exceptions to appropriate HTTP status codes
- Returns consistent JSON error responses
- Logs exceptions for debugging

### 3. Exception Mapping

| Exception Type | HTTP Status Code | Use Case |
|---------------|------------------|----------|
| `ValidationException` | 400 Bad Request | Invalid input data |
| `DuplicateCustomerException` | 409 Conflict | Duplicate email or name+DOB |
| `CustomerNotFoundException` | 404 Not Found | Customer not found |
| `ArgumentException` | 400 Bad Request | Invalid arguments |
| `ArgumentNullException` | 400 Bad Request | Null arguments |
| Other exceptions | 500 Internal Server Error | Unexpected errors |

## 📝 Error Response Format

All errors are returned in a consistent JSON format:

```json
{
  "error": "Error message here",
  "statusCode": 400,
  "timestamp": "2024-01-01T12:00:00Z"
}
```

## 🔧 Usage Examples

### In Command Handlers

```csharp
// Validation error
if (string.IsNullOrWhiteSpace(email))
    throw new ValidationException("Email is required");

// Duplicate check
if (await _repo.AnyAsync(c => c.Email == email))
    throw new DuplicateCustomerException("A customer with this email already exists");
```

### In Repository

```csharp
public async Task<T> GetByIdAsync(Guid id)
{
    var entity = await _dbSet.FindAsync(id);
    if (entity == null)
        throw new CustomerNotFoundException(id);
    return entity;
}
```

### In Controllers

Controllers are simplified - no try-catch needed! The middleware handles everything:

```csharp
[HttpPost]
public async Task<IActionResult> Create([FromBody] CreateCustomerCommand command)
{
    var id = await _mediator.Send(command);
    return Ok(id);
    // Exceptions are automatically caught and handled by middleware
}
```

## 🎯 Benefits

1. **Consistent Error Responses**: All errors follow the same format
2. **Proper HTTP Status Codes**: Correct status codes for different error types
3. **Clean Controllers**: No try-catch boilerplate in controllers
4. **Centralized Logging**: All exceptions are logged in one place
5. **Type Safety**: Custom exceptions provide compile-time safety
6. **Separation of Concerns**: Domain exceptions in Domain layer, handling in Presentation layer

## 📋 Exception Flow

```
1. Handler throws DomainException
   ↓
2. Exception bubbles up through MediatR
   ↓
3. Controller receives exception
   ↓
4. GlobalExceptionHandlerMiddleware catches it
   ↓
5. Maps to HTTP status code
   ↓
6. Returns JSON error response
   ↓
7. Logs exception for debugging
```

## 🧪 Testing

Exceptions can be tested in unit tests:

```csharp
[Test]
public async Task Handle_WithInvalidEmail_ShouldThrowValidationException()
{
    var command = new CreateCustomerCommand(..., "invalid-email", ...);
    
    await Assert.ThrowsAsync<ValidationException>(async () => 
        await _handler.Handle(command, CancellationToken.None));
}
```

## 🔍 Logging

All exceptions are automatically logged with:
- Exception message
- Stack trace
- Timestamp
- Request context

Check your application logs to see exception details.

## 🚀 Best Practices

1. ✅ Use specific exception types (ValidationException, CustomerNotFoundException, etc.)
2. ✅ Throw exceptions early in the request pipeline
3. ✅ Let the middleware handle HTTP response formatting
4. ✅ Include meaningful error messages
5. ✅ Don't catch exceptions in controllers unless you need specific handling
6. ✅ Log exceptions at the middleware level

## 📚 Related Files

- `Mc2.CrudTest.Core.Domain/Exceptions/DomainException.cs` - Exception definitions
- `Mc2.CrudTest.Presentation/Server/Middleware/GlobalExceptionHandlerMiddleware.cs` - Exception handler
- `Mc2.CrudTest.Presentation/Server/Program.cs` - Middleware registration
- `Mc2.CrudTest.Infrastructure/CommandHandlers/` - Handler implementations using exceptions
- `Mc2.CrudTest.Infrastructure/Repositories/Repository.cs` - Repository using exceptions

