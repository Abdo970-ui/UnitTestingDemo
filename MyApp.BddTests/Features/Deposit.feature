Feature: Deposit money
  As a bank customer
  I want to deposit money
  So that my balance increases

  Background:
    Given a new bank account

  @smoke
  Scenario: Deposit increases the balance
    When I deposit 100
    Then the balance should be 100

  Scenario Outline: Deposit of a non-positive amount is rejected
    When I try to deposit <amount>
    Then the operation should fail with "Deposit amount must be positive"
    And the balance should be 0

    Examples:
      | amount |
      | 0      |
      | -50    |