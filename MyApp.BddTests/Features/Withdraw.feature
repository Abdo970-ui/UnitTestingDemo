Feature: Withdraw money
  As a bank customer
  I want to withdraw money
  So that I can use my funds

  Background:
    Given an account with a balance of 100

  @smoke
  Scenario Outline: Withdraw reduces the balance
    When I withdraw <amount>
    Then the balance should be <expected>

    Examples:
      | amount | expected |
      | 30     | 70       |
      | 100    | 0        |
      | 1      | 99       |

  Scenario: Withdraw more than the balance is rejected
    When I try to withdraw 150
    Then the operation should fail with "Insufficient funds"
    And the balance should be 100

  Scenario Outline: Withdraw of a non-positive amount is rejected
    When I try to withdraw <amount>
    Then the operation should fail with "Withdrawal amount must be positive"
    And the balance should be 100

    Examples:
      | amount |
      | 0      |
      | -10    |