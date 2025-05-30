# Customer CRUD API

A clean, test-driven .NET 7 Web API that manages customer records using Clean Architecture, CQRS, MediatR, and FluentValidation. Acceptance tests are written in BDD style using SpecFlow.

## 🧱 Architecture

This solution follows Clean Architecture principles and consists of:

- **API Layer** – ASP.NET Core Web API with MediatR for input dispatching
- **Application Layer** – Business logic and CQRS implementation
- **Domain Layer** – Core entities and validation rules
- **Infrastructure Layer** – Database context and persistence using Entity Framework Core
- **Tests** – BDD-style acceptance tests using SpecFlow

## ✅ Features

### CRUD Operations for Customers

- **Create Customer**
  - Validates email, Iranian phone number, and IBAN
  - Ensures uniqueness of email and full name
- **Update Customer**
  - Allows editing all fields with the same validation rules
- **Delete Customer**
  - Deletes an existing customer
- **Read Customers**
  - Get all customers
  - Get a single customer by ID

## 🛠 Technologies

- .NET 7
- MediatR
- FluentValidation
- SpecFlow (BDD with Gherkin syntax)
- Entity Framework Core (InMemory for tests)

## 🧪 BDD Tests

Each feature is tested using BDD scenarios:

- `CreateCustomer.feature`
- `UpdateCustomer.feature`
- `DeleteCustomer.feature`
- `ReadCustomer.feature`

Test automation follows the Given–When–Then format and separates:

- `.feature` files for scenarios
- `StepDefinitions` delegating to a Driver class
- `Driver` class that abstracts HTTP interactions

## 📦 Validation Rules

* **Email**: Valid format, unique
* **Phone**: Must be a valid Iranian mobile number starting with `+989`
* **Bank Account**: Must be a valid Iranian Bank Account with 26 characters
* **Date of Birth**: Must be in the past

## 📂 Folder Structure

```
Mc2.CrudTest/
│
├── Application/
│   ├── Abstractions/
│   ├── Common/
│   ├── Customers/
│   │   ├── Commands/
│   │   ├── Queries/
│   │   └── Dtos/
│
├── Domain/
├── Infrastructure/
├── Server/
│   └── Contracts/
│   └── Controllers/
│   └── Middlewares/
├── Tests/
│   ├── Features/
│   ├── Steps/
│   └── Drivers/
│   └── Hooks/
└── README.md
```