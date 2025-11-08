Feature: Customer Manager
  As an operator
  I want to create, update, delete and list customers
  So that I can manage the customer database

  Scenario: Operator creates a new customer
    Given the system is running
    And the customer database is empty
    And I have entered the following customer information
      | FirstName | LastName | DateOfBirth | PhoneNumber  | Email                | BankAccountNumber           |
      | John      | Doe      | 1985-05-01  | +33612345678 | john.doe@example.com | FR1420041010050500013M02606 |
    When I create a new customer
    Then the customer should be successfully created
