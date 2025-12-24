Feature: Customer Manager

As an operator I wish to be able to Create, Update, Delete customers and list all customers

@create_customer
Scenario: Operator creates a new customer
	Given the customer database is empty
	When the operator creates a customer with the following details
		| FirstName           | John              |
		| LastName            | Doe               |
		| DateOfBirth         | 1990-01-15        |
		| PhoneNumber         | 09121234567       |
		| Email               | john@example.com  |
		| BankAccountNumber   | IR1234567890123456789012 |
	Then the customer should be created successfully with a unique ID
	And the customer should be retrievable from the database

@create_duplicate_email
Scenario: Operator cannot create a customer with duplicate email
	Given a customer with email 'jane@example.com' already exists
	When the operator creates a customer with the following details
		| FirstName           | Jane              |
		| LastName            | Smith             |
		| DateOfBirth         | 1995-05-20        |
		| PhoneNumber         | 09129876543       |
		| Email               | jane@example.com  |
		| BankAccountNumber   | IR1234567890123456789012 |
	Then the creation should fail with error containing 'already exists'

@create_duplicate_customer
Scenario: Operator cannot create a duplicate customer by FirstName, LastName, DateOfBirth
	Given a customer 'Ali' 'Reza' with birthdate '1992-03-10' already exists
	When the operator creates a customer with the following details
		| FirstName           | Ali               |
		| LastName            | Reza              |
		| DateOfBirth         | 1992-03-10        |
		| PhoneNumber         | 09101111111       |
		| Email               | ali.reza@example.com |
		| BankAccountNumber   | IR1234567890123456789012 |
	Then the creation should fail with error containing 'already exists'

@validate_phone
Scenario: Operator cannot create a customer with invalid mobile number
	Given the customer database is empty
	When the operator tries to create a customer with invalid mobile number '12345'
	Then the creation should fail with validation error

@validate_email
Scenario: Operator cannot create a customer with invalid email
	Given the customer database is empty
	When the operator tries to create a customer with invalid email 'not-an-email'
	Then the creation should fail with validation error

@list_customers
Scenario: Operator can list all customers
	Given the following customers exist in the database
		| FirstName | LastName | DateOfBirth | PhoneNumber  | Email              | BankAccountNumber |
		| John      | Doe      | 1990-01-15  | 09121234567  | john@example.com   | IR1234567890123456789012 |
		| Jane      | Smith    | 1995-05-20  | 09129876543  | jane@example.com   | IR1234567890123456789012 |
		| Ali       | Reza     | 1992-03-10  | 09101111111  | ali@example.com    | IR1234567890123456789012 |
	When the operator requests to list all customers
	Then the operator should receive 3 customers
	And the first customer should have FirstName 'John'

@get_customer_by_id
Scenario: Operator can get a customer by ID
	Given a customer 'Fatima' 'Ahmadi' with email 'fatima@example.com' exists with phone '09101234567' and account 'IR1234567890123456789012'
	When the operator requests to get the customer by ID
	Then the customer details should be returned
	And the returned customer should have FirstName 'Fatima'
	And the returned customer should have LastName 'Ahmadi'

@update_customer
Scenario: Operator can update an existing customer
	Given a customer 'Mohammad' 'Hassan' with email 'mohammad@example.com' exists with phone '09121111111' and account 'IR1234567890123456789012'
	When the operator updates the customer with the following details
		| FirstName           | Mohammad              |
		| LastName            | Hassan                |
		| DateOfBirth         | 1988-07-22            |
		| PhoneNumber         | 09159999999           |
		| Email               | mohammad.new@example.com |
		| BankAccountNumber   | IR9876543210987654321098 |
	Then the customer should be updated successfully
	And the customer's email should now be 'mohammad.new@example.com'

@delete_customer
Scenario: Operator can delete a customer
Given a customer 'Sara' 'Noor' with email 'sara@example.com' exists with phone '09101234567' and account 'IR1234567890123456789012'
When the operator deletes the customer
Then the customer should be deleted successfully
And the customer should not be retrievable from the database

@get_nonexistent_customer
Scenario: Operator cannot get a customer that does not exist
Given the customer database is empty
When the operator requests to get a customer with a non-existent ID
Then the request should fail with 404 Not Found error
