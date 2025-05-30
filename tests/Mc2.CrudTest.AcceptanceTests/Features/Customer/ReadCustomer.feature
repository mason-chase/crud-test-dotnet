Feature: Read Customer
  In order to view customer details
  As an API consumer
  I want to retrieve a list of customers or a specific customer by ID

  Scenario: Get all customers
    When I send a GET request to '/api/customer'
    Then the response status code should be 200 OK

  Scenario: Get a customer by ID
    Given the following customer exists:
      | FirstName | LastName | Email             | PhoneNumber   | BankAccountNumber     | DateOfBirth  |
      | John      | Doe      | john@example.com  | +989123456789 | IR062960000000100324200001 | 1990-01-01  |
    When I retrieve the customer by ID
    Then the response status code should be 200 OK
    And the response should contain the customer's information

  Scenario: Get a non-existing customer by ID
    When I send a GET request to '/api/customer/00000000-0000-0000-0000-000000000000'
    Then the response status code should be 404 Not Found
