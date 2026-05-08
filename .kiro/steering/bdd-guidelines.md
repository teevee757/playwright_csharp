---
inclusion: fileMatch
fileMatchPattern: "**/*.feature"
---

# BDD and Gherkin Guidelines

## Atomic Scenario Principle

Each scenario tests ONE behavior. If you need "and" to describe what it tests, split it.

```gherkin
# ✅ Atomic
Scenario: Adding item to cart increases cart count
  Given I am viewing a product
  When I click add to cart
  Then the cart count should increase by 1

# ❌ Non-atomic (tests two things)
Scenario: Adding item to cart and checking out
  Given I am viewing a product
  When I click add to cart
  Then the cart count should increase by 1
  When I go to checkout
  Then I should see the checkout form
```

## Scenario Outline for Data Variations

Don't duplicate scenarios for different data — use Scenario Outline:

```gherkin
# ✅ Good: one scenario, multiple data sets
Scenario Outline: Login with different roles
  Given I am on the login page
  When I login as "<role>"
  Then I should see the "<dashboard>" dashboard

  Examples:
    | role  | dashboard |
    | admin | Admin     |
    | user  | User      |

# ❌ Bad: duplicated scenarios
Scenario: Admin login
  Given I am on the login page
  When I login as "admin"
  Then I should see the "Admin" dashboard

Scenario: User login
  Given I am on the login page
  When I login as "user"
  Then I should see the "User" dashboard
```

## Background for Shared Setup

Use Background for steps common to ALL scenarios in a feature:

```gherkin
Background:
  Given I am logged in as "customer@test.com"
  And I am on the products page
```

Only put steps in Background that EVERY scenario in the file needs.

## Tag Usage

```gherkin
@smoke @auth          # Feature-level tags (apply to all scenarios)
Feature: Authentication

  @positive @P0       # Scenario-level tags
  Scenario: Successful login
```

Required tags:
- At least one suite tag: `@smoke`, `@regression`, `@e2e`, `@integration`
- Priority for critical paths: `@P0`, `@P1`

Optional tags:
- Feature area: `@auth`, `@cart`, `@checkout`
- Browser-specific: `@chromium`, `@firefox`, `@webkit`
- Environment: `@dev`, `@staging`

## Step Writing Rules

1. Steps should be reusable across scenarios
2. Use quotes for variable data: `When I search for "laptop"`
3. Keep steps at the user's level of abstraction (not implementation)
4. Given = state setup, When = action, Then = assertion

```gherkin
# ✅ Good: user-level language
Given I am logged in as "admin"
When I navigate to user management
Then I should see 10 users listed

# ❌ Bad: implementation details
Given I set cookie "session_id" to "abc123"
When I send GET request to "/api/users"
Then the response JSON has 10 items
```

## Step Definition Patterns

```csharp
// ✅ Good: one step = one action, uses page objects
[When(@"I add ""(.*)"" to my cart")]
public async Task WhenIAddToMyCart(string product)
{
    await _productPage.AddToCartAsync(product);
}

// ❌ Bad: step does too much
[When(@"I add product and checkout")]
public async Task WhenIAddAndCheckout()
{
    await _page.ClickAsync(".add-btn");
    await _page.ClickAsync(".cart-icon");
    await _page.ClickAsync(".checkout-btn");
    await _page.FillAsync("#address", "123 St");
}
```

## Orchestration Integration

Test ordering, dependencies, and data requirements live in the YAML orchestration manifest — NOT in Gherkin. Feature files stay clean and business-readable.

The YAML references scenarios by: `"Features/Path/File.feature::Scenario Name"`
