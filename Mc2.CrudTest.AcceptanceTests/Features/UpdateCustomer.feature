Feature: Update Customer

  @UpdateCustomer
  Scenario: Update existing customer
    Given a customer with ID 1 exists with first name "Ali", last name "Daie", and date of birth 1980-01-01
    When the update customer command is handled with first name "Karim", last name "Daie", and date of birth 1985-01-01 for ID 1
    Then the result should be success with customer id 1