Feature: Update Customer

  Scenario: Successfully update an existing customer
    Given a customer exists with Id "c56a4180-65aa-42ec-a945-5fd21dec0538"
    When I update the customer with Id "c56a4180-65aa-42ec-a945-5fd21dec0538" with valid data
      | FirstName | John     |
      | LastName  | Doe      |
      | Email     | john.doe@example.com |
      | PhoneNumber | +989123456789 |
      | BankAccountNumber | IR12345678901234567890123456 |
      | DateOfBirth | 1990-01-01 |

    Then the update should be successful

  Scenario: Fail to update when customer does not exist
    Given no customer exists with Id "11111111-1111-1111-1111-111111111111"
    When I update the customer with Id "11111111-1111-1111-1111-111111111111" with valid data
      | FirstName | Jane     |
      | LastName  | Smith    |
      | Email     | jane.smith@example.com |
      | PhoneNumber | +989198765432 |
      | BankAccountNumber | IR65432109876543210987654321 |
      | DateOfBirth | 1985-05-05 |

    Then the update should fail with not found error

  Scenario Outline: Fail to update with invalid data
    Given a customer exists with Id "<Id>"
    When I update the customer with Id "<Id>" with invalid data
      | FirstName | <FirstName> |
      | LastName  | <LastName>  |
      | Email     | <Email>     |
      | PhoneNumber | <PhoneNumber> |
      | BankAccountNumber | <BankAccountNumber> |
      | DateOfBirth | <DateOfBirth> |

    Then the update should fail with validation errors

    Examples:
      | Id                                  | FirstName | LastName | Email           | PhoneNumber   | BankAccountNumber          | DateOfBirth |
      | c56a4180-65aa-42ec-a945-5fd21dec0538 |          | Doe      | invalidemail    | +989123456789 | IR12345678901234567890123456 | 1990-01-01  |
      | c56a4180-65aa-42ec-a945-5fd21dec0538 | John     |          | john@example.com| invalidphone  | IR12345678901234567890123456 | 1990-01-01  |
      | c56a4180-65aa-42ec-a945-5fd21dec0538 | John     | Doe      | john@example.com| +989123456789 | invalidiban                | 1990-01-01  |
