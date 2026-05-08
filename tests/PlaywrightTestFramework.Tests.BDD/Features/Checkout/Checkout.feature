@e2e @checkout
Feature: Checkout Process
  As a customer
  I want to complete a purchase
  So that I can receive my ordered items

  @positive
  Scenario: User proceeds to checkout
    Given I am logged in as "customer@test.com"
    And I have items in my cart
    When I click proceed to checkout
    Then I should see the checkout page
    And I should see shipping options

  @positive
  Scenario: User enters shipping info
    Given I am on the checkout page
    When I enter my shipping address
    And I select a shipping method
    And I click continue
    Then I should see the payment step

  @positive
  Scenario: User enters payment
    Given I am on the payment step
    When I enter card number "4111111111111111"
    And I enter expiry "12/28"
    And I enter CVV "123"
    And I click place order
    Then the payment should be processed

  @positive
  Scenario: User sees order confirmation
    Given my order has been placed
    Then I should see the order confirmation page
    And I should see an order number
    And I should see the order summary
