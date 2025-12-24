# CRUD Test Implementation Guide

## Project Overview

This is a complete implementation of a Customer CRUD application following professional software engineering practices:

- **Clean Architecture**: Separation of concerns across Domain, Application, Infrastructure, and Presentation layers
- **TDD/BDD**: Test-Driven Development with SpecFlow acceptance tests
- **DDD**: Domain-Driven Design principles for business logic
- **CQRS**: Command Query Responsibility Separation pattern with MediatR
- **Validation**: FluentValidation for input validation and Google LibPhoneNumber for phone validation

## Project Structure

```
Mc2.CrudTest.Domain/                      (Business Logic & Entities)
├── Entities/
│   └── Customer.cs                        (Core domain model with factory methods)
├── Exceptions/
│   └── DomainExceptions.cs               (Custom domain exceptions)
└── Repositories/
    └── ICustomerRepository.cs            (Data access abstraction)

Mc2.CrudTest.Application/                 (CQRS & Business Rules)
├── DTOs/
│   └── CustomerDtos.cs                   (Data Transfer Objects)
├── Commands/
│   └── CustomerCommands.cs               (Create, Update, Delete operations)
├── Queries/
│   └── CustomerQueries.cs                (Read operations)
├── Validators/
│   └── CustomerValidators.cs             (FluentValidation rules + LibPhoneNumber)
└── ServiceCollectionExtensions.cs        (Dependency Injection configuration)

Mc2.CrudTest.Infrastructure/              (Data Persistence)
├── Data/
│   └── CrudTestDbContext.cs             (EF Core DbContext with proper indexing)
├── Repositories/
│   └── CustomerRepository.cs             (EF Core implementation of ICustomerRepository)
└── ServiceCollectionExtensions.cs        (Infrastructure DI registration)

Mc2.CrudTest.Presentation.Server/         (REST API)
└── Controllers/
    └── CustomersController.cs            (RESTful endpoints with proper HTTP status codes)

Mc2.CrudTest.UnitTests/                   (Unit Tests)
├── Domain/
│   └── CustomerEntityTests.cs            (Entity business logic tests)
├── Application/
│   └── CreateCustomerCommandValidatorTests.cs (Command validator tests)
└── Infrastructure/
    └── CrudTestDbContextTests.cs         (Data context tests)

Mc2.CrudTest.AcceptanceTests/             (BDD Tests)
├── Features/
│   └── CustomerManager.feature           (Gherkin scenarios)
├── Steps/
│   └── CustomerManagerSteps.cs           (SpecFlow step definitions)
└── Hooks/
    └── Hook.cs                           (Scenario lifecycle management)
```

## Technical Stack

- **.NET 7.0** - Latest LTS framework
- **Entity Framework Core 7.0** - ORM for database access
- **MediatR 12.1** - CQRS pattern implementation
- **FluentValidation 11.5** - Validation framework
- **Google LibPhoneNumber** - Phone number validation (mobile only)
- **SpecFlow 3.9** - BDD acceptance testing
- **NUnit 3.13** - Unit testing framework
- **FluentAssertions 6.2** - Fluent assertion library
- **Moq 4.18** - Mocking framework for unit tests

## Key Features Implemented

### ✅ Customer Model

- FirstName, LastName, DateOfBirth
- PhoneNumber (mobile only, validated with LibPhoneNumber)
- Email (unique, valid email format)
- BankAccountNumber (IBAN format validation)
- Audit fields: CreatedAt, UpdatedAt

### ✅ Validation Rules

1. **Email**: Must be valid and unique in database
2. **Phone Number**: Must be valid mobile number (not landline) - validated using Google LibPhoneNumber
3. **Bank Account**: Must be valid IBAN format
4. **Customer Uniqueness**: FirstName + LastName + DateOfBirth must be unique
5. **DateOfBirth**: Must be in the past and within reasonable range

### ✅ API Endpoints

| Method | Endpoint              | Description              |
| ------ | --------------------- | ------------------------ |
| GET    | `/api/customers`      | Get all customers        |
| GET    | `/api/customers/{id}` | Get customer by ID       |
| POST   | `/api/customers`      | Create new customer      |
| PUT    | `/api/customers/{id}` | Update existing customer |
| DELETE | `/api/customers/{id}` | Delete customer          |

### ✅ HTTP Status Codes

- `200 OK` - Successful GET and PUT
- `201 Created` - Successful POST (with Location header)
- `204 No Content` - Successful DELETE
- `400 Bad Request` - Validation errors
- `404 Not Found` - Customer not found
- `500 Internal Server Error` - Server errors

### ✅ BDD Scenarios Covered

1. Create new customer successfully
2. Prevent duplicate emails
3. Prevent duplicate customers (name + DOB)
4. Validate phone numbers (mobile only)
5. Validate email format
6. List all customers
7. Get customer by ID
8. Update existing customer
9. Delete customer
10. Handle non-existent customers

## Database Configuration

### Entity Indexes

```
Primary Key: Customer.Id (GUID)

Unique Indexes:
- Email (unique constraint)
- FirstName + LastName + DateOfBirth (unique constraint for customer uniqueness)

Column Constraints:
- FirstName: VARCHAR(100), Required
- LastName: VARCHAR(100), Required
- DateOfBirth: DateTime, Required
- PhoneNumber: VARCHAR(20), Required (optimized for mobile numbers)
- Email: VARCHAR(255), Required
- BankAccountNumber: VARCHAR(34), Required
- CreatedAt: DateTime, Required, Default (UTC Now)
- UpdatedAt: DateTime, Nullable
```

### Connection String

Development (LocalDB):

```
Server=(localdb)\mssqllocaldb;Database=CrudTestDb;Trusted_Connection=true;
```

## Environment Configuration

### Overview

Sensitive configuration values (database credentials, connection details) are extracted from the `docker-compose.yml` file into environment variables for improved security and flexibility.

### Files

- `.env`: Local environment configuration (git-ignored) - contains actual values for development
- `.env.example`: Template file (committed to git) - shows required configuration variables

### Configuration Variables

```env
# Database Configuration
MSSQL_SA_PASSWORD=YourSecurePassword123!
MSSQL_PID=Developer
MSSQL_ACCEPT_EULA=Y

# Application Configuration
ASPNETCORE_ENVIRONMENT=Production
DB_SERVER=mssql
DB_PORT=1433
DB_NAME=CrudTestDb
DB_USER=sa
DB_PASSWORD=YourSecurePassword123!

# Network
ASPNETCORE_URLS=http://+:80
```

### Docker Compose Integration

The `docker-compose.yml` file now uses environment variable substitution with `${VARIABLE_NAME}` syntax:

```yaml
services:
  mssql:
    environment:
      ACCEPT_EULA: ${MSSQL_ACCEPT_EULA}
      SA_PASSWORD: ${MSSQL_SA_PASSWORD}
      MSSQL_PID: ${MSSQL_PID}
    healthcheck:
      test:
        [
          "CMD-SHELL",
          "/opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P '${MSSQL_SA_PASSWORD}' -Q 'SELECT 1'",
        ]

  app:
    environment:
      ASPNETCORE_ENVIRONMENT: ${ASPNETCORE_ENVIRONMENT}
      ConnectionStrings__DefaultConnection: "Server=${DB_SERVER},${DB_PORT};Database=${DB_NAME};User Id=${DB_USER};Password=${DB_PASSWORD};"
```

### Setup Instructions

1. Copy `.env.example` to `.env`:
   ```bash
   cp .env.example .env
   ```
2. Update values in `.env` with your actual configuration
3. Run Docker Compose:
   ```bash
   docker-compose up -d
   ```

### Security Best Practices

- ✅ Sensitive credentials are NOT stored in version control
- ✅ `.env` file is git-ignored
- ✅ `.env.example` serves as template documentation
- ✅ Environment variables separate configuration from code
- ✅ Different values can be used for development, staging, and production

## Running the Application

### Prerequisites

- .NET 7.0 SDK
- SQL Server LocalDB or SQL Server instance

### Build

```bash
dotnet build
```

### Run Server

```bash
cd Mc2.CrudTest.Presentation/Server
dotnet run
```

Server will run on: `https://localhost:5001`

## Testing Strategy

### Unit Tests (Mc2.CrudTest.UnitTests)

Comprehensive unit tests covering each layer of the application:

#### Domain Layer Tests
- `CustomerEntityTests`: Tests for Customer entity factory and update methods
  - Valid entity creation
  - Null/invalid input validation
  - Entity state changes
  - Business rule enforcement

#### Application Layer Tests
- `CreateCustomerCommandValidatorTests`: Tests for command validation
  - Valid command validation
  - Field-level validation (email format, IBAN format)
  - Date range validation (DateOfBirth)
  - Required field validation
  - Phone number format validation (mobile only)

#### Infrastructure Layer Tests
- `CrudTestDbContextTests`: Tests for database context configuration
  - DbContext initialization
  - Entity mapping verification
  - In-memory database setup for isolated testing

#### Test Framework Stack
- **NUnit**: Primary unit testing framework
- **FluentAssertions**: Fluent API for readable assertions
- **Moq**: Mocking framework for isolating dependencies

### Running Tests

**Unit Tests:**
```bash
dotnet test Mc2.CrudTest.UnitTests
```

**Acceptance Tests:**
```bash
dotnet test Mc2.CrudTest.AcceptanceTests
```

**All Tests:**
```bash
dotnet test
```

### Run Acceptance Tests

```bash
dotnet test Mc2.CrudTest.AcceptanceTests
```

## Design Patterns & Principles

### 1. **Clean Architecture**

Each layer has a specific responsibility:

- **Domain**: Contains business rules, entities, and interfaces
- **Application**: Orchestrates operations using CQRS
- **Infrastructure**: Implements data persistence
- **Presentation**: Exposes API endpoints

### 2. **CQRS (Command Query Responsibility Separation)**

- **Commands**: CreateCustomerCommand, UpdateCustomerCommand, DeleteCustomerCommand
- **Queries**: GetCustomerByIdQuery, GetAllCustomersQuery
- MediatR pipelines for request handling

### 3. **Domain-Driven Design**

- **Entities**: Customer with Factory method (Create) and Update method
- **Value Objects**: Phone validation encapsulated in validators
- **Domain Exceptions**: Specific exceptions for business rule violations

### 4. **Dependency Injection**

Each layer registers its services:

```csharp
// Application layer
builder.Services.AddApplicationServices();

// Infrastructure layer
builder.Services.AddInfrastructureServices(connectionString);
```

### 5. **Validation**

Multi-layered validation:

- DTO Validators (FluentValidation)
- Custom validation rules in Application Commands
- Database constraints

## Git Commits Strategy

Each commit demonstrates clear decision-making:

1. **Setup**: Infrastructure and project structure
2. **Domain Model**: Entity definitions and interfaces
3. **Persistence**: Database context and repository implementation
4. **Application**: CQRS commands, queries, and validators
5. **Presentation**: REST API controllers
6. **Testing**: BDD scenarios and step definitions

Each commit message includes:

- What was done
- Why it was done this way
- Technical details of implementation

## Error Handling

### Application Errors

- `CustomerNotFoundException`: When customer not found
- `DuplicateEmailException`: When email already exists
- `DuplicateCustomerException`: When customer (name + DOB) already exists

### Validation Errors

- Custom validation messages for each field
- Property-level error responses in API

## Future Enhancements

### Optional: Blazor Frontend

- CRUD operations UI
- Real-time validation
- Customer dashboard

### Optional: Event Sourcing

- Log all customer state changes
- Audit trail implementation
- Event-based integration

## Performance Considerations

1. **Phone Number Storage**: Optimized to 20 characters (varchar(20))
2. **Indexes**: Strategic placement for uniqueness and query performance
3. **Async/Await**: All database operations are async for scalability
4. **No-Tracking Queries**: Read operations use AsNoTracking() for performance

## Testing Strategy

### BDD Acceptance Tests

- SpecFlow features define business requirements
- Step definitions execute against real domain logic
- In-memory database for fast, isolated testing

### Coverage

- ✅ CRUD operations (Create, Read, Update, Delete)
- ✅ Validation rules
- ✅ Uniqueness constraints
- ✅ Error scenarios
- ✅ Edge cases

## Code Quality

- **Clean Code**: Following C# naming conventions and principles
- **Documentation**: XML comments on public APIs
- **SOLID Principles**: Single Responsibility, Dependency Injection, etc.
- **Error Messages**: Meaningful messages for business exceptions
