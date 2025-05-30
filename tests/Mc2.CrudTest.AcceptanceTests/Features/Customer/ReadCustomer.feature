Feature: Get Customer
  As an API client
  I want to retrieve customer data
  So that I can view all or individual customer information

  Background:
    Given the following customer exists:
      | FirstName | LastName | Email                  | PhoneNumber    | BankAccountNumber        | DateOfBirth |
      | John      | Doe      | john.doe@example.com   | +989123456789  | IR820540102680020817909002 | 1985-05-20 |

  Scenario: Get all customers
    When the client requests all customers
    Then the response should contain the created customer

  Scenario: Get customer by id
    When the client requests the customer by id
    Then the response should be the created customer
