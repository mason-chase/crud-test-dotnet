Feature: Customer Manager

As an operator I wish to be able to Create, Update, Delete customers and list all customers

Scenario: Operator creates a customer
Given I have valid customer details
When I create the customer
Then the customer is saved successfully

Scenario: Operator lists customers
Given there are customers in the database
When I request all customers
Then I receive a list of customers

Scenario: Operator updates a customer
Given a customer exists
When I update the customer details
Then the customer is updated successfully

Scenario: Operator deletes a customer
Given a customer exists
When I delete the customer
Then the customer is deleted successfully