@e2e @cart
Feature: Shopping Cart
  As a customer
  I want to manage items in my cart
  So that I can prepare for checkout

  @positive
  Scenario: User adds product to cart
    Given I am logged in as "customer@test.com"
    And I am viewing a product
    When I click the add to cart button
    Then the cart count should increase by 1
    And I should see a confirmation message

  @positive
  Scenario: User views cart
    Given I am logged in as "customer@test.com"
    And I have items in my cart
    When I navigate to the cart page
    Then I should see all cart items
    And I should see the cart total
