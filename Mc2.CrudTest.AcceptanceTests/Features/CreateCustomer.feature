Feature: Create Customer
  As an admin
  I want to create a new customer
  So that the customer is added to the database

  Scenario: Successfully creating a new customer
    Given a customer with first name "John", last name "Daie", and date of birth 1980-01-01
    When the create customer command is handled
    Then the result should be success with customer id

