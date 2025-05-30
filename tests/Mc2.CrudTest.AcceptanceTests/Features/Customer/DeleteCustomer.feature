Feature: Delete Customer
  As an admin
  I want to delete a customer
  So that I can remove inactive or invalid records

  Scenario: Successfully deleting an existing customer
    Given a valid customer exists
    When I delete the customer
    Then the customer should no longer exist

  Scenario: Deleting a non-existent customer
    When I delete a customer with a non-existent ID
    Then I should receive a not found response
