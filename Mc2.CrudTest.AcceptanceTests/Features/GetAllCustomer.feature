Feature: Get All Customers
  As an admin
  I want to retrieve all customers
  So that I can view the list of all customers

  Scenario: Successfully retrieving all customers
    Given there are customers in the database
    When the get all customers query is handled
    Then the result should be success with the list of customers
