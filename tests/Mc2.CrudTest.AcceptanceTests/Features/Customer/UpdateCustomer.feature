Feature: Update Customer

  Scenario: Successfully update an existing customer
    Given a customer exists with Id "5F3750A0-FECF-4BB1-B4B4-3D7FC7DCD2B9"
    When I update the customer with Id "5F3750A0-FECF-4BB1-B4B4-3D7FC7DCD2B9" with valid data
      | FirstName | LastName | Email                  | PhoneNumber    | BankAccountNumber | DateOfBirth  |
      | John      | Doe      | john@example.com       | +989123456789  | IR820540102680020817909002 | 1990-01-01 |

    Then the update should be successful

  Scenario: Fail to update when customer does not exist
    Given no customer exists with Id "11111111-1111-1111-1111-111111111111"
    When I update the customer with Id "11111111-1111-1111-1111-111111111111" with valid data
      | FirstName | LastName | Email                  | PhoneNumber    | BankAccountNumber | DateOfBirth  |
      | John      | Doe      | john@example.com       | +989123456789  | IR820540102680020817909002 | 1990-01-01 |

    Then the update should fail with not found error

  Scenario Outline: Fail to update with invalid data
    Given a customer exists with Id "<Id>"
    When I update the customer with Id "<Id>" with invalid data
      | FirstName | LastName | Email                  | PhoneNumber    | BankAccountNumber | DateOfBirth  |
      | <FirstName>      | <LastName>      | <Email>     | <PhoneNumber>  | <BankAccountNumber> | <DateOfBirth> |

    Then the update should fail with validation errors

    Examples:
      | Id                                  | FirstName | LastName | Email           | PhoneNumber   | BankAccountNumber          | DateOfBirth |
      | 5F3750A0-FECF-4BB1-B4B4-3D7FC7DCD2B9 |          | Doe      | invalidemail    | +989123456789 | IR820540102680020817909002 | 1990-01-01  |
      | 5F3750A0-FECF-4BB1-B4B4-3D7FC7DCD2B9 | John     |          | john@example.com| invalidphone  | IR820540102680020817909002 | 1990-01-01  |
      | 5F3750A0-FECF-4BB1-B4B4-3D7FC7DCD2B9 | John     | Doe      | john@example.com| +989123456789 | invalidiban                | 1990-01-01  |
