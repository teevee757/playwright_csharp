@smoke @auth
Feature: User Authentication
  As a registered user
  I want to log in to the application
  So that I can access my account

  @positive
  Scenario: User navigates to login
    Given I am on the home page
    When I click the login link
    Then I should see the login form

  @positive
  Scenario: Successful login with valid credentials
    Given I am on the login page
    When I enter email "customer@test.com"
    And I enter password "Test123!"
    And I click the sign in button
    Then I should be redirected to the dashboard
    And I should see a welcome message
