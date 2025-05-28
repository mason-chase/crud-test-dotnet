Feature: Create Customer
  In order to register new customers
  As a system
  I want to validate input and store valid customer records

  Scenario: Successfully create a customer
    When I create a customer with:
      | FirstName | LastName | Email                  | PhoneNumber    | BankAccountNumber | DateOfBirth  |
      | John      | Doe      | john@example.com       | +989123456789  | IR820540102680020817909002 | 1990-01-01 |
    Then the response status code should be 201
    And the customer with email "john@example.com" should exist

  Scenario: Reject invalid phone number
    When I create a customer with:
      | FirstName | LastName | Email                  | PhoneNumber  | BankAccountNumber | DateOfBirth  |
      | John      | Doe      | john@example.com       | invalidphone | IR820540102680020817909002 | 1990-01-01 |
    Then the response status code should be 400
    And the error message should contain "Invalid mobile number"

    Scenario: Reject customer with invalid bank account number
  When I create a customer with:
    | FirstName | LastName | Email            | PhoneNumber    | BankAccountNumber   | DateOfBirth  |
    | Mary      | Smith    | mary@example.com | +989123456789  | INVALIDIBAN         | 1991-03-01   |
  Then the response status code should be 400
  And the error message should contain "Invalid bank account number"

  Scenario: Reject duplicate email
    Given a customer exists with email "john@example.com"
    When I create a customer with:
      | FirstName | LastName | Email                  | PhoneNumber   | BankAccountNumber | DateOfBirth  |
      | Jane      | Smith    | john@example.com       | +989123456780 | IR820540102680020817909002 | 1992-05-10 |
    Then the response status code should be 400
    And the error message should contain "Email must be unique"

  Scenario: Reject duplicate name and date of birth
    Given a customer exists with name "John" "Doe" and birth date "1990-01-01"
    When I create a customer with:
      | FirstName | LastName | Email                  | PhoneNumber   | BankAccountNumber | DateOfBirth  |
      | John      | Doe      | john2@example.com      | +989123456788 | IR820540102680020817909002 | 1990-01-01 |
    Then the response status code should be 400
    And the error message should contain "Customer with this name and birth date already exists"
