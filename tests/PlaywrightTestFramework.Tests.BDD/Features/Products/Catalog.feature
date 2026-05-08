@regression @catalog
Feature: Product Catalog
  As a customer
  I want to browse and search products
  So that I can find items to purchase

  @positive
  Scenario: User views product catalog
    Given I am logged in as "customer@test.com"
    When I navigate to the products page
    Then I should see a list of products
    And each product should display name and price

  @positive
  Scenario: User searches for product
    Given I am on the products page
    When I search for "laptop"
    Then I should see products matching "laptop"
    And the results should be ordered by relevance

  @positive
  Scenario: User views product details
    Given I am on the products page
    When I click on the first product
    Then I should see the product detail page
    And I should see the product description
    And I should see the add to cart button
