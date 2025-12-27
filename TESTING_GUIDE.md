# Testing Guide - BDD and TDD

This project implements both **BDD (Behavior-Driven Development)** and **TDD (Test-Driven Development)**.

## 📋 Overview

### BDD (Behavior-Driven Development)
- **Location**: `Mc2.CrudTest.AcceptanceTests`
- **Framework**: SpecFlow with NUnit
- **Purpose**: Tests end-to-end scenarios from a user/operator perspective
- **Tests**: Integration tests that verify complete workflows

### TDD (Test-Driven Development)
- **Location**: `Mc2.CrudTest.UnitTests`
- **Framework**: NUnit with Moq and FluentAssertions
- **Purpose**: Unit tests for individual components
- **Tests**: Fast, isolated unit tests with mocked dependencies

---

## 🧪 Running BDD Tests (SpecFlow)

### Prerequisites
- Visual Studio with SpecFlow extension, OR
- .NET SDK 8.0

### Method 1: Visual Studio
1. Open **Test Explorer** (Test → Test Explorer)
2. Build the solution
3. You'll see tests organized by feature files
4. Right-click and **Run** or **Debug**

### Method 2: .NET CLI
```bash
# Navigate to test project
cd Mc2.CrudTest.AcceptanceTests

# Run all BDD tests
dotnet test

# Run with detailed output
dotnet test --logger "console;verbosity=detailed"

# Run specific feature
dotnet test --filter "FullyQualifiedName~CustomerManager"
```

### Method 3: Rider/VS Code
- Use built-in test runner
- Tests appear in test explorer

### BDD Test Scenarios
The following scenarios are tested:
1. ✅ **Operator creates a customer** - Validates customer creation workflow
2. ✅ **Operator lists customers** - Validates retrieving all customers
3. ✅ **Operator updates a customer** - Validates customer update workflow
4. ✅ **Operator deletes a customer** - Validates customer deletion workflow

### Viewing BDD Reports
After running tests, you can generate Living Documentation:
```bash
dotnet test --logger "trx;LogFileName=test-results.trx"
```

---

## 🔬 Running TDD Unit Tests

### Method 1: Visual Studio
1. Open **Test Explorer**
2. Build the solution
3. Run all tests or specific test classes

### Method 2: .NET CLI
```bash
# Navigate to unit test project
cd Mc2.CrudTest.UnitTests

# Run all unit tests
dotnet test

# Run with coverage
dotnet test /p:CollectCoverage=true

# Run specific test class
dotnet test --filter "FullyQualifiedName~CustomerTests"
```

### Method 3: Rider/VS Code
- Use built-in test runner

### Unit Test Structure

```
Mc2.CrudTest.UnitTests/
├── Domain/
│   └── CustomerTests.cs          # Domain entity tests
├── CommandHandlers/
│   └── CreateCustomerHandlerTests.cs  # Command handler tests
└── README.md                     # TDD documentation
```

### Current Unit Tests
- ✅ **Customer Domain Tests**: Test entity creation, update, delete
- ✅ **CreateCustomerHandler Tests**: Test command handler with validations

---

## 🎯 TDD Workflow

### Red-Green-Refactor Cycle

1. **🔴 Red**: Write a failing test
   ```csharp
   [Test]
   public void NewFeature_ShouldWork()
   {
       // Arrange
       // Act
       // Assert - This will fail initially
   }
   ```

2. **🟢 Green**: Write minimal code to pass
   ```csharp
   // Implement just enough to make test pass
   ```

3. **♻️ Refactor**: Improve code while keeping tests green
   ```csharp
   // Clean up, optimize, improve design
   // Run tests again to ensure they still pass
   ```

---

## 📊 Test Coverage

### What's Tested

#### BDD (Acceptance Tests)
- ✅ Complete CRUD workflows
- ✅ End-to-end integration
- ✅ Database interactions
- ✅ Event sourcing

#### TDD (Unit Tests)
- ✅ Domain entity logic
- ✅ Command handlers
- ✅ Validation rules
- ✅ Business rules

### What Could Be Added
- [ ] Query handler unit tests
- [ ] Repository unit tests
- [ ] Event store unit tests
- [ ] Validation edge cases
- [ ] Error handling scenarios

---

## 🐛 Troubleshooting

### BDD Tests Not Running
1. **Check SpecFlow extension**: Install SpecFlow extension in Visual Studio
2. **Rebuild solution**: Clean and rebuild
3. **Check feature file**: Ensure `.feature` file is included in project

### Unit Tests Not Running
1. **Check NuGet packages**: Restore packages
2. **Check project references**: Ensure test project references target projects
3. **Check namespaces**: Ensure using statements are correct

### Common Issues

**Issue**: "Test adapter not found"
```bash
# Solution: Restore packages
dotnet restore
```

**Issue**: "SpecFlow tests not discovered"
```bash
# Solution: Rebuild solution
dotnet clean
dotnet build
```

---

## 📝 Writing New Tests

### Adding a BDD Scenario

1. Edit `CustomerManager.feature`:
```gherkin
Scenario: Operator validates duplicate email
Given a customer exists with email "test@example.com"
When I try to create a customer with email "test@example.com"
Then I should receive a duplicate email error
```

2. Implement step definitions in `CustomerSteps.cs`:
```csharp
[Given(@"a customer exists with email ""(.*)""")]
public async Task GivenACustomerExistsWithEmail(string email)
{
    // Implementation
}
```

### Adding a Unit Test

1. Create test class:
```csharp
[TestFixture]
public class MyFeatureTests
{
    [Test]
    public void MyFeature_ShouldWork()
    {
        // Arrange
        // Act
        // Assert
    }
}
```

---

## ✅ Best Practices

### BDD
- ✅ Write scenarios in business language
- ✅ One scenario = one behavior
- ✅ Use Given-When-Then structure
- ✅ Keep scenarios independent

### TDD
- ✅ Test one thing at a time
- ✅ Use descriptive test names
- ✅ Follow AAA pattern (Arrange-Act-Assert)
- ✅ Mock external dependencies
- ✅ Keep tests fast and isolated

---

## 🚀 Quick Start

```bash
# Run all tests
dotnet test

# Run only BDD tests
dotnet test --filter "FullyQualifiedName~AcceptanceTests"

# Run only unit tests
dotnet test --filter "FullyQualifiedName~UnitTests"

# Run with coverage
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

---

## 📚 Resources

- [SpecFlow Documentation](https://docs.specflow.org/)
- [NUnit Documentation](https://docs.nunit.org/)
- [Moq Documentation](https://github.com/moq/moq4)
- [FluentAssertions Documentation](https://fluentassertions.com/)

