Feature: Delete Customer
  @DeleteCustomer
  Scenario: Delete an existing customer
    Given a customer with ID 1 exists with first name "Ali", last name "Daie", and date of birth 1995-02-02
    When the delete customer command is handled for ID 1
    Then the result should be success with customer id 1