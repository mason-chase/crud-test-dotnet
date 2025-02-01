Feature: Get Customer by ID
  As an admin
  I want to retrieve a customer by their ID
  So that I can view the customer's details

  Scenario: Successfully retrieving a customer by ID
    Given a customer exists with id 1
    When the get customer by id query is handled
    Then the result should be success with customer details

