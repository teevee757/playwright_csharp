---
name: Test Design Validator
description: Validates test scenarios follow atomic principles, detects multiple behaviors, and suggests decomposition
triggers:
  - fileMatch: "**/*.feature"
  - fileMatch: "**/StepDefinitions/**/*.cs"
---

# Test Design Validator

## Purpose

Ensures all test scenarios follow the atomic test principle: each test validates one specific behavior or assertion. Detects scenarios that test multiple behaviors and suggests decomposition.

## Validation Rules

### Rule 1: Atomic Scenario Principle

Each scenario MUST validate exactly ONE behavior. Detect violations:

**Indicators of non-atomic scenarios:**
- More than 3 "Then" steps (likely testing multiple outcomes)
- Multiple unrelated "When" steps (testing multiple actions)
- Scenario name contains "and" connecting unrelated behaviors
- Step definitions that perform multiple assertions on different elements

**Example violation:**
```gherkin
# ❌ Non-atomic: tests login AND dashboard content AND navigation
Scenario: User logs in and sees dashboard with correct data and can navigate
  Given I am on the login page
  When I enter valid credentials
  And I click login
  Then I should see the dashboard
  And I should see my profile name
  And I should see recent orders
  And I should be able to click settings
  And the navigation menu should have 5 items
```

**Suggested decomposition:**
```gherkin
# ✅ Atomic: one behavior per scenario
Scenario: Successful login redirects to dashboard
  Given I am on the login page
  When I enter valid credentials
  And I click login
  Then I should be redirected to the dashboard

Scenario: Dashboard displays user profile
  Given I am logged in
  When I view the dashboard
  Then I should see my profile name

Scenario: Dashboard shows recent orders
  Given I am logged in
  When I view the dashboard
  Then I should see recent orders
```

### Rule 2: Test Naming Convention

Scenario names MUST clearly describe the single behavior being tested:
- Use format: `[Subject] [action] [expected outcome]`
- Avoid vague names like "Test login" or "Check page"
- Avoid compound names with "and" connecting unrelated behaviors

### Rule 3: Step Definition Quality

Step definitions MUST:
- Perform a single logical action or assertion
- Not contain multiple `await Expect(...)` calls on unrelated elements
- Not mix navigation with assertion
- Use page object methods, not raw locators

### Rule 4: Duplicate Detection

Before creating a new scenario, check existing scenarios for:
- Same Given-When-Then pattern with different data (use Scenario Outline instead)
- Same behavior tested in a different feature file
- Overlapping step definitions that could be reused

### Rule 5: Tag Consistency

Scenarios MUST have appropriate tags:
- At least one suite tag (@smoke, @regression, @e2e)
- Priority tag if P0 or P1
- Feature area tag matching the feature file location

## How to Use

When reviewing or creating feature files, apply these rules:

1. Count the "Then" steps — more than 3 is a red flag
2. Check if the scenario name describes ONE behavior
3. Verify step definitions are single-purpose
4. Search existing features for duplicate coverage
5. Ensure proper tagging

## Output Format

When violations are found, report:
```
⚠️ Test Design Violation: [Rule Name]
File: [path]
Scenario: [name]
Issue: [description]
Suggestion: [how to fix]
```
