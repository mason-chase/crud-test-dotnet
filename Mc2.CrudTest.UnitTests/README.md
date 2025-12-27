# Unit Tests (TDD)

This project contains unit tests following Test-Driven Development (TDD) principles.

## Running Tests

### Using Visual Studio
1. Open Test Explorer (Test → Test Explorer)
2. Build the solution
3. Run All Tests

### Using .NET CLI
```bash
dotnet test
```

### Using Rider/VS Code
Use the built-in test runner

## Test Structure

- **Domain Tests**: Test domain entities and business logic
- **Command Handler Tests**: Test CQRS command handlers with mocked dependencies
- **Query Handler Tests**: Test CQRS query handlers
- **Repository Tests**: Test repository implementations

## TDD Principles

1. **Red**: Write a failing test first
2. **Green**: Write minimal code to make it pass
3. **Refactor**: Improve code while keeping tests green

## Example Test Flow

```csharp
[Test]
public void Create_WithValidData_ShouldCreateCustomer()
{
    // Arrange - Set up test data
    // Act - Execute the method
    // Assert - Verify the result
}
```

