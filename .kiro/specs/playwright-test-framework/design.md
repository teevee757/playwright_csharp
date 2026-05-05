# Design Document: Playwright Test Framework

## Overview

This document describes the design of an AI-assisted C# and Playwright test automation framework built on .NET 9 and C# 13. The framework follows industry best practices for test automation, emphasizing maintainability, scalability, and ease of use for developers new to C#.

### Key Design Principles

1. **Atomic Test Design**: Each test validates one specific behavior
2. **DRY (Don't Repeat Yourself)**: No duplication in scenarios or code
3. **Page Object Model**: UI interactions encapsulated in reusable classes
4. **BDD Support**: Gherkin syntax for business-readable tests
5. **Multi-Layer Testing**: UI, API, and Database testing in one framework
6. **AI-Assisted Development**: Kiro skills enforce best practices
7. **Performance First**: Parallel execution, auth state reuse, optimized CI/CD
8. **Security Minded**: Secure configuration, no hardcoded secrets
9. **Modern C#**: Leverage C# 13 and .NET 9 features

### Technology Stack

- **.NET 9**: Latest .NET runtime with performance improvements
- **C# 13**: Modern language features (collection expressions, primary constructors)
- **Playwright for .NET**: Cross-browser automation library
- **Reqnroll**: Open-source BDD framework (SpecFlow successor)
- **NUnit**: Test runner with parallel execution support
- **Entity Framework Core 9**: Database access and testing
- **FluentAssertions**: Readable assertion library
- **Bogus**: Fake data generation for testing
- **GitHub Actions**: CI/CD automation

## Architecture

### High-Level Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                     Test Execution Layer                     │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │
│  │ BDD Scenarios│  │  NUnit Tests │  │  API Tests   │      │
│  │  (Reqnroll)  │  │              │  │              │      │
│  └──────────────┘  └──────────────┘  └──────────────┘      │
└─────────────────────────────────────────────────────────────┘
                            │
┌─────────────────────────────────────────────────────────────┐
│                    Test Orchestration Layer                  │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │
│  │ Step Defs    │  │ Test Fixtures│  │  Test Hooks  │      │
│  │              │  │              │  │              │      │
│  └──────────────┘  └──────────────┘  └──────────────┘      │
└─────────────────────────────────────────────────────────────┘
                            │
┌─────────────────────────────────────────────────────────────┐
│                      Abstraction Layer                       │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │
│  │ Page Objects │  │  API Clients │  │  DB Helpers  │      │
│  │              │  │              │  │              │      │
│  └──────────────┘  └──────────────┘  └──────────────┘      │
└─────────────────────────────────────────────────────────────┘
                            │
┌─────────────────────────────────────────────────────────────┐
│                    Infrastructure Layer                      │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │
│  │ Playwright   │  │ HTTP Client  │  │  EF Core     │      │
│  │ Browser API  │  │              │  │              │      │
│  └──────────────┘  └──────────────┘  └──────────────┘      │
└─────────────────────────────────────────────────────────────┘
                            │
┌─────────────────────────────────────────────────────────────┐
│                      Support Services                        │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │
│  │ Config Mgmt  │  │  Logging     │  │  Reporting   │      │
│  │              │  │              │  │              │      │
│  └──────────────┘  └──────────────┘  └──────────────┘      │
└─────────────────────────────────────────────────────────────┘
                            │
┌─────────────────────────────────────────────────────────────┐
│                      AI Assistance Layer                     │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │
│  │ Test Design  │  │  Code Quality│  │  Kiro Rules  │      │
│  │  Validator   │  │  Validator   │  │              │      │
│  └──────────────┘  └──────────────┘  └──────────────┘      │
└─────────────────────────────────────────────────────────────┘
```

### Project Structure

```
PlaywrightTestFramework.sln
│
├── src/
│   ├── PlaywrightTestFramework.Core/
│   │   ├── Browser/
│   │   │   ├── BrowserFactory.cs
│   │   │   ├── BrowserOptions.cs
│   │   │   └── ContextManager.cs
│   │   ├── Configuration/
│   │   │   ├── TestConfiguration.cs
│   │   │   ├── EnvironmentConfig.cs
│   │   │   └── ConfigurationExtensions.cs
│   │   ├── Logging/
│   │   │   ├── TestLogger.cs
│   │   │   └── LoggingExtensions.cs
│   │   └── Utilities/
│   │       ├── WaitHelpers.cs
│   │       └── RetryPolicy.cs
│   │
│   ├── PlaywrightTestFramework.PageObjects/
│   │   ├── Base/
│   │   │   ├── BasePage.cs
│   │   │   └── BaseComponent.cs
│   │   ├── Pages/
│   │   │   ├── LoginPage.cs
│   │   │   ├── DashboardPage.cs
│   │   │   └── ...
│   │   └── Components/
│   │       ├── NavigationComponent.cs
│   │       └── ...
│   │
│   ├── PlaywrightTestFramework.Api/
│   │   ├── Clients/
│   │   │   ├── BaseApiClient.cs
│   │   │   ├── UserApiClient.cs
│   │   │   └── ...
│   │   ├── Models/
│   │   │   ├── ApiRequest.cs
│   │   │   ├── ApiResponse.cs
│   │   │   └── ...
│   │   └── Authentication/
│   │       ├── TokenManager.cs
│   │       └── AuthenticationHelper.cs
│   │
│   ├── PlaywrightTestFramework.Data/
│   │   ├── Context/
│   │   │   └── TestDbContext.cs
│   │   ├── Repositories/
│   │   │   ├── IRepository.cs
│   │   │   └── GenericRepository.cs
│   │   ├── Seeders/
│   │   │   ├── DataSeeder.cs
│   │   │   ├── DataFactory.cs
│   │   │   └── DataTemplates/
│   │   └── Builders/
│   │       ├── UserBuilder.cs
│   │       └── ...
│   │
│   └── PlaywrightTestFramework.Mocks/
│       ├── MockServer.cs
│       ├── MockDataGenerator.cs
│       └── RouteHandlers/
│
├── tests/
│   ├── PlaywrightTestFramework.Tests.BDD/
│   │   ├── Features/
│   │   │   ├── Authentication/
│   │   │   │   └── Login.feature
│   │   │   ├── UserManagement/
│   │   │   └── ...
│   │   ├── StepDefinitions/
│   │   │   ├── AuthenticationSteps.cs
│   │   │   ├── UserManagementSteps.cs
│   │   │   └── ...
│   │   ├── Hooks/
│   │   │   ├── TestHooks.cs
│   │   │   └── AuthenticationHooks.cs
│   │   └── Support/
│   │       ├── ScenarioContext.cs
│   │       └── TestDataContext.cs
│   │
│   ├── PlaywrightTestFramework.Tests.Unit/
│   │   ├── PageObjects/
│   │   ├── Utilities/
│   │   └── ...
│   │
│   └── PlaywrightTestFramework.Tests.Integration/
│       ├── Api/
│       ├── Database/
│       └── ...
│
├── demo/
│   ├── DemoApp.Web/
│   │   └── (Sample e-commerce application)
│   └── DemoApp.Api/
│       └── (Sample API application)
│
├── .kiro/
│   ├── steering/
│   │   ├── csharp-best-practices.md
│   │   ├── playwright-patterns.md
│   │   ├── page-object-model.md
│   │   └── bdd-guidelines.md
│   ├── skills/
│   │   ├── test-design-validator.md
│   │   └── code-quality-validator.md
│   └── settings/
│       └── mcp.json
│
├── .github/
│   └── workflows/
│       ├── ci.yml
│       └── nightly-tests.yml
│
├── config/
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   ├── appsettings.Staging.json
│   └── .env.example
│
├── .editorconfig
├── Directory.Build.props
├── Directory.Packages.props
└── README.md
```

## Components and Interfaces

### 1. Browser Management

#### BrowserFactory

Responsible for creating and configuring Playwright browser instances.

```csharp
// Modern C# 13 with primary constructor
public class BrowserFactory(IConfiguration configuration, ILogger<BrowserFactory> logger)
{
    private readonly BrowserOptions _options = configuration
        .GetSection("Browser")
        .Get<BrowserOptions>() ?? new();

    public async Task<IBrowser> CreateBrowserAsync(BrowserType browserType = BrowserType.Chromium)
    {
        logger.LogInformation("Creating {BrowserType} browser", browserType);
        
        var playwright = await Playwright.CreateAsync();
        
        return browserType switch
        {
            BrowserType.Chromium => await playwright.Chromium.LaunchAsync(_options.ToLaunchOptions()),
            BrowserType.Firefox => await playwright.Firefox.LaunchAsync(_options.ToLaunchOptions()),
            BrowserType.Webkit => await playwright.Webkit.LaunchAsync(_options.ToLaunchOptions()),
            _ => throw new ArgumentException($"Unsupported browser type: {browserType}")
        };
    }
}

// Using C# 13 collection expressions
public record BrowserOptions
{
    public bool Headless { get; init; } = true;
    public int SlowMo { get; init; } = 0;
    public string[] Args { get; init; } = [];
    
    public BrowserTypeLaunchOptions ToLaunchOptions() => new()
    {
        Headless = Headless,
        SlowMo = SlowMo,
        Args = Args
    };
}
```

#### ContextManager

Manages browser contexts with authentication state reuse.

```csharp
public class ContextManager(IBrowser browser, IConfiguration configuration)
{
    private readonly Dictionary<string, string> _authStates = [];
    
    public async Task<IBrowserContext> CreateContextAsync(
        string? authProfile = null,
        BrowserNewContextOptions? options = null)
    {
        options ??= new BrowserNewContextOptions();
        
        // Load authentication state if profile specified
        if (authProfile is not null && _authStates.TryGetValue(authProfile, out var statePath))
        {
            options.StorageStatePath = statePath;
        }
        
        return await browser.NewContextAsync(options);
    }
    
    public async Task SaveAuthenticationStateAsync(
        IBrowserContext context,
        string profileName)
    {
        var statePath = Path.Combine("auth-states", $"{profileName}.json");
        await context.StorageStateAsync(new() { Path = statePath });
        _authStates[profileName] = statePath;
    }
}
```

### 2. Page Object Model

#### BasePage

Base class for all page objects with common functionality.

```csharp
public abstract class BasePage(IPage page, ILogger logger)
{
    protected IPage Page { get; } = page;
    protected ILogger Logger { get; } = logger;
    
    // Fluent interface for navigation
    public async Task<TPage> NavigateToAsync<TPage>(string url) where TPage : BasePage
    {
        Logger.LogInformation("Navigating to {Url}", url);
        await Page.GotoAsync(url);
        await WaitForPageLoadAsync();
        return (TPage)this;
    }
    
    // Web-first assertions with auto-waiting
    protected async Task AssertElementVisibleAsync(ILocator locator, string elementName)
    {
        Logger.LogDebug("Asserting {ElementName} is visible", elementName);
        await Expect(locator).ToBeVisibleAsync();
    }
    
    // Resilient locator strategies
    protected ILocator GetByRoleAndText(string role, string text) =>
        Page.GetByRole(AriaRole.Parse(role), new() { Name = text });
    
    protected virtual Task WaitForPageLoadAsync() =>
        Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
}
```

#### Example Page Object

```csharp
public class LoginPage(IPage page, ILogger<LoginPage> logger) 
    : BasePage(page, logger)
{
    // Locators using Playwright best practices
    private ILocator EmailInput => Page.GetByLabel("Email");
    private ILocator PasswordInput => Page.GetByLabel("Password");
    private ILocator LoginButton => Page.GetByRole(AriaRole.Button, new() { Name = "Log in" });
    private ILocator ErrorMessage => Page.GetByRole(AriaRole.Alert);
    
    // Fluent interface for actions
    public async Task<LoginPage> EnterEmailAsync(string email)
    {
        Logger.LogInformation("Entering email: {Email}", email);
        await EmailInput.FillAsync(email);
        return this;
    }
    
    public async Task<LoginPage> EnterPasswordAsync(string password)
    {
        Logger.LogInformation("Entering password");
        await PasswordInput.FillAsync(password);
        return this;
    }
    
    public async Task<DashboardPage> ClickLoginAsync()
    {
        Logger.LogInformation("Clicking login button");
        await LoginButton.ClickAsync();
        
        // Wait for navigation
        await Page.WaitForURLAsync("**/dashboard");
        
        return new DashboardPage(Page, logger);
    }
    
    // Validation methods
    public async Task<bool> IsErrorDisplayedAsync() =>
        await ErrorMessage.IsVisibleAsync();
    
    public async Task<string> GetErrorMessageAsync() =>
        await ErrorMessage.TextContentAsync() ?? string.Empty;
}
```

### 3. BDD Integration with Reqnroll

#### Feature File Example

```gherkin
@smoke @authentication
Feature: User Authentication
  As a user
  I want to log in to the application
  So that I can access my account

  Background:
    Given the application is running
    And I am on the login page

  @positive
  Scenario: Successful login with valid credentials
    When I enter valid email "user@example.com"
    And I enter valid password
    And I click the login button
    Then I should be redirected to the dashboard
    And I should see a welcome message

  @negative
  Scenario: Failed login with invalid credentials
    When I enter email "invalid@example.com"
    And I enter password "wrongpassword"
    And I click the login button
    Then I should see an error message "Invalid credentials"
    And I should remain on the login page

  @data-driven
  Scenario Outline: Login with different user roles
    When I login as "<role>" user
    Then I should see "<dashboard>" dashboard
    And I should have "<permissions>" permissions

    Examples:
      | role  | dashboard | permissions |
      | admin | Admin     | full        |
      | user  | User      | limited     |
      | guest | Guest     | read-only   |
```

#### Step Definitions

```csharp
[Binding]
public class AuthenticationSteps(
    ScenarioContext scenarioContext,
    LoginPage loginPage,
    ILogger<AuthenticationSteps> logger)
{
    [Given(@"I am on the login page")]
    public async Task GivenIAmOnTheLoginPage()
    {
        await loginPage.NavigateToAsync<LoginPage>("/login");
    }
    
    [When(@"I enter valid email ""(.*)""")]
    public async Task WhenIEnterValidEmail(string email)
    {
        await loginPage.EnterEmailAsync(email);
    }
    
    [When(@"I enter valid password")]
    public async Task WhenIEnterValidPassword()
    {
        var password = scenarioContext.Get<string>("TestPassword");
        await loginPage.EnterPasswordAsync(password);
    }
    
    [When(@"I click the login button")]
    public async Task WhenIClickTheLoginButton()
    {
        var dashboardPage = await loginPage.ClickLoginAsync();
        scenarioContext.Set(dashboardPage, "DashboardPage");
    }
    
    [Then(@"I should be redirected to the dashboard")]
    public async Task ThenIShouldBeRedirectedToTheDashboard()
    {
        var dashboardPage = scenarioContext.Get<DashboardPage>("DashboardPage");
        await dashboardPage.AssertOnDashboardAsync();
    }
}
```

#### Hooks for Setup and Teardown

```csharp
[Binding]
public class TestHooks(
    IConfiguration configuration,
    BrowserFactory browserFactory,
    ContextManager contextManager,
    ILogger<TestHooks> logger)
{
    private IBrowser? _browser;
    private IBrowserContext? _context;
    private IPage? _page;
    
    [BeforeScenario]
    public async Task BeforeScenario(ScenarioContext scenarioContext)
    {
        logger.LogInformation("Starting scenario: {ScenarioTitle}", 
            scenarioContext.ScenarioInfo.Title);
        
        _browser = await browserFactory.CreateBrowserAsync();
        
        // Reuse auth state if scenario is tagged with @authenticated
        var authProfile = scenarioContext.ScenarioInfo.Tags.Contains("authenticated") 
            ? "default" 
            : null;
        
        _context = await contextManager.CreateContextAsync(authProfile);
        _page = await _context.NewPageAsync();
        
        // Store in scenario context for dependency injection
        scenarioContext.Set(_page, "Page");
    }
    
    [AfterScenario]
    public async Task AfterScenario(ScenarioContext scenarioContext)
    {
        // Capture screenshot on failure
        if (scenarioContext.TestError is not null && _page is not null)
        {
            var screenshotPath = Path.Combine(
                "screenshots",
                $"{scenarioContext.ScenarioInfo.Title}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
            
            await _page.ScreenshotAsync(new() { Path = screenshotPath });
            logger.LogError("Test failed. Screenshot saved to {Path}", screenshotPath);
        }
        
        // Cleanup
        await _page?.CloseAsync()!;
        await _context?.CloseAsync()!;
        await _browser?.CloseAsync()!;
        
        logger.LogInformation("Scenario completed: {ScenarioTitle}", 
            scenarioContext.ScenarioInfo.Title);
    }
}
```

### 4. API Testing

#### BaseApiClient

```csharp
public abstract class BaseApiClient(
    HttpClient httpClient,
    IConfiguration configuration,
    ILogger logger)
{
    protected HttpClient HttpClient { get; } = httpClient;
    protected ILogger Logger { get; } = logger;
    protected string BaseUrl { get; } = configuration["Api:BaseUrl"] 
        ?? throw new InvalidOperationException("API BaseUrl not configured");
    
    protected async Task<TResponse> GetAsync<TResponse>(string endpoint)
    {
        Logger.LogInformation("GET {Endpoint}", endpoint);
        var response = await HttpClient.GetAsync($"{BaseUrl}/{endpoint}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TResponse>() 
            ?? throw new InvalidOperationException("Failed to deserialize response");
    }
    
    protected async Task<TResponse> PostAsync<TRequest, TResponse>(
        string endpoint, 
        TRequest request)
    {
        Logger.LogInformation("POST {Endpoint}", endpoint);
        var response = await HttpClient.PostAsJsonAsync($"{BaseUrl}/{endpoint}", request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TResponse>() 
            ?? throw new InvalidOperationException("Failed to deserialize response");
    }
}
```

#### Example API Client

```csharp
public class UserApiClient(
    HttpClient httpClient,
    IConfiguration configuration,
    ILogger<UserApiClient> logger) 
    : BaseApiClient(httpClient, configuration, logger)
{
    public Task<UserResponse> GetUserAsync(int userId) =>
        GetAsync<UserResponse>($"users/{userId}");
    
    public Task<UserResponse> CreateUserAsync(CreateUserRequest request) =>
        PostAsync<CreateUserRequest, UserResponse>("users", request);
    
    public async Task<bool> DeleteUserAsync(int userId)
    {
        var response = await HttpClient.DeleteAsync($"{BaseUrl}/users/{userId}");
        return response.IsSuccessStatusCode;
    }
}
```

### 5. Database Testing

#### TestDbContext

```csharp
public class TestDbContext(DbContextOptions<TestDbContext> options) 
    : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Order> Orders { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Configure relationships
        modelBuilder.Entity<Order>()
            .HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId);
    }
}
```

#### Data Seeder

```csharp
public class DataSeeder(TestDbContext context, ILogger<DataSeeder> logger)
{
    public async Task SeedUsersAsync(int count = 10)
    {
        logger.LogInformation("Seeding {Count} users", count);
        
        var faker = new Faker<User>()
            .RuleFor(u => u.Email, f => f.Internet.Email())
            .RuleFor(u => u.FirstName, f => f.Name.FirstName())
            .RuleFor(u => u.LastName, f => f.Name.LastName())
            .RuleFor(u => u.CreatedAt, f => f.Date.Past());
        
        var users = faker.Generate(count);
        await context.Users.AddRangeAsync(users);
        await context.SaveChangesAsync();
    }
    
    public async Task CleanupAsync()
    {
        logger.LogInformation("Cleaning up test data");
        context.Users.RemoveRange(context.Users);
        await context.SaveChangesAsync();
    }
}
```

### 6. Configuration Management

#### TestConfiguration

```csharp
public class TestConfiguration
{
    public BrowserOptions Browser { get; set; } = new();
    public ApiOptions Api { get; set; } = new();
    public DatabaseOptions Database { get; set; } = new();
    public AuthenticationOptions Authentication { get; set; } = new();
    public ParallelOptions Parallel { get; set; } = new();
}

public record ApiOptions
{
    public required string BaseUrl { get; init; }
    public int TimeoutSeconds { get; init; } = 30;
    public Dictionary<string, string> Headers { get; init; } = [];
}

public record DatabaseOptions
{
    public required string ConnectionString { get; init; }
    public string Provider { get; init; } = "SqlServer";
    public bool UseInMemory { get; init; } = false;
}

public record ParallelOptions
{
    public int MaxDegreeOfParallelism { get; init; } = 4;
    public bool EnableParallelExecution { get; init; } = true;
}
```

#### Configuration Loading

```csharp
public static class ConfigurationExtensions
{
    public static IConfiguration BuildTestConfiguration(this IConfigurationBuilder builder)
    {
        var environment = Environment.GetEnvironmentVariable("TEST_ENVIRONMENT") ?? "Development";
        
        return builder
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile($"appsettings.{environment}.json", optional: true)
            .AddEnvironmentVariables()
            .AddUserSecrets<TestConfiguration>(optional: true)
            .Build();
    }
}
```

## Data Models

### Test Data Models

```csharp
// Using C# 13 primary constructors and required properties
public record User
{
    public int Id { get; init; }
    public required string Email { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public DateTime CreatedAt { get; init; }
    public List<Order> Orders { get; init; } = [];
}

public record Order
{
    public int Id { get; init; }
    public required int UserId { get; init; }
    public User? User { get; init; }
    public required decimal Total { get; init; }
    public OrderStatus Status { get; init; }
    public DateTime OrderDate { get; init; }
}

public enum OrderStatus
{
    Pending,
    Processing,
    Shipped,
    Delivered,
    Cancelled
}
```

### Data Builders

```csharp
// Fluent builder pattern for test data
public class UserBuilder
{
    private string _email = "test@example.com";
    private string _firstName = "Test";
    private string _lastName = "User";
    private DateTime _createdAt = DateTime.UtcNow;
    
    public UserBuilder WithEmail(string email)
    {
        _email = email;
        return this;
    }
    
    public UserBuilder WithName(string firstName, string lastName)
    {
        _firstName = firstName;
        _lastName = lastName;
        return this;
    }
    
    public UserBuilder CreatedAt(DateTime date)
    {
        _createdAt = date;
        return this;
    }
    
    public User Build() => new()
    {
        Email = _email,
        FirstName = _firstName,
        LastName = _lastName,
        CreatedAt = _createdAt
    };
}

// Usage
var user = new UserBuilder()
    .WithEmail("john@example.com")
    .WithName("John", "Doe")
    .Build();
```

## Correctness Properties

*A property is a characteristic or behavior that should hold true across all valid executions of a system—essentially, a formal statement about what the system should do. Properties serve as the bridge between human-readable specifications and machine-verifiable correctness guarantees.*


### Property 1: Configuration Environment Override

*For any* environment name and configuration key, loading configuration with that environment should apply environment-specific overrides correctly, with environment values taking precedence over base values.

**Validates: Requirements 2.1**

### Property 2: Web-First Assertion Auto-Wait

*For any* web-first assertion on a dynamic element, the assertion should automatically wait and retry until the condition is met or timeout occurs, without requiring explicit wait statements.

**Validates: Requirements 5.2**

### Property 3: Test Data Builder Validity

*For any* complex object created using a data builder, the resulting object should be valid and satisfy all required properties and constraints.

**Validates: Requirements 6.9**

### Property 4: Test Data Isolation

*For any* two test runs executing in sequence or parallel, data created or modified in one test should not be visible or affect the execution of the other test.

**Validates: Requirements 6.10, 7.3, 21.11, 22.4**

### Property 5: Screenshot Capture on Failure

*For any* test that fails (assertion error or exception), a screenshot should be automatically captured and attached to the test report with a timestamp and test name.

**Validates: Requirements 9.2**

### Property 6: Sensitive Data Sanitization

*For any* log entry containing sensitive data patterns (passwords, API keys, tokens, credit cards), the sensitive portions should be masked or redacted in the log output.

**Validates: Requirements 11.5**

### Property 7: Retry Logic for Flaky Operations

*For any* operation marked as flaky (network requests, dynamic content), when the operation fails, it should be automatically retried up to the configured maximum attempts before reporting failure.

**Validates: Requirements 14.3**

### Property 8: Authentication State Reuse

*For any* set of tests using the same authentication profile, authentication should occur only once, and the authentication state (cookies, tokens, or session) should be reused across all tests in the set.

**Validates: Requirements 16.1, 16.18, 16.19**

### Property 9: API Contract Validation

*For any* API response and corresponding JSON schema, validation should correctly identify when the response violates the schema and report the specific violations.

**Validates: Requirements 17.9**

### Property 10: Visual Regression Detection

*For any* two screenshots (baseline and current), visual comparison should detect pixel differences above the configured threshold and generate a diff image highlighting the changes.

**Validates: Requirements 18.1**

### Property 11: Accessibility Violation Reporting

*For any* page scanned for accessibility issues, all WCAG violations should be reported with their severity level (critical, serious, moderate, minor) and include remediation guidance.

**Validates: Requirements 19.3**

### Property 12: Scenario Outline Data-Driven Execution

*For any* BDD scenario outline with N example rows, executing the scenario should result in N separate test executions, one for each example row, with each execution using the corresponding row's data.

**Validates: Requirements 21.4**

### Property 13: Database Transaction Rollback

*For any* database operation performed within a test transaction, all changes should be automatically rolled back after the test completes, leaving the database in its original state.

**Validates: Requirements 22.4**

### Property 14: Idempotent Data Seeding

*For any* data seeding operation, executing the seeding multiple times should produce the same final database state as executing it once, without creating duplicate records or violating constraints.

**Validates: Requirements 23.10**

### Property 15: Referential Integrity in Seeded Data

*For any* seeded data containing foreign key relationships, all foreign key references should point to existing records, maintaining referential integrity throughout the seeded dataset.

**Validates: Requirements 23.12**

### Property 16: Failed Test Identification in Suite

*For any* test suite execution that contains failures, the test report should clearly identify which specific atomic test(s) failed, including their full path, name, and failure reason.

**Validates: Requirements 24.15**

### Property 17: Tag Expression Filtering

*For any* valid tag expression (using AND, OR, NOT operators) and test collection, applying the filter should select exactly the set of tests whose tags satisfy the boolean expression.

**Validates: Requirements 25.4**

### Property 18: Atomic Test Principle Validation

*For any* proposed test scenario, the Kiro skill should detect if the scenario contains multiple independent behaviors or assertions and recommend decomposition into separate atomic tests.

**Validates: Requirements 26.3, 26.4**

### Property 19: Duplicate Scenario Detection

*For any* new test scenario, the Kiro skill should identify existing scenarios that cover the same behavior by analyzing Given-When-Then steps and test intent, and recommend reuse or consolidation.

**Validates: Requirements 27.2, 27.3**

### Property 20: Network Request Mocking

*For any* network request pattern (URL, method, headers), route interception should successfully intercept matching requests and return the configured mock response instead of making the actual network call.

**Validates: Requirements 28.5**

## Error Handling

### Exception Hierarchy

```csharp
// Base exception for all framework exceptions
public abstract class TestFrameworkException(string message, Exception? innerException = null) 
    : Exception(message, innerException)
{
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public Dictionary<string, object> Context { get; } = [];
}

// Specific exception types
public class ElementNotFoundException(string locator, string? context = null) 
    : TestFrameworkException($"Element not found: {locator}. Context: {context}")
{
    public string Locator { get; } = locator;
}

public class TimeoutException(string operation, int timeoutMs) 
    : TestFrameworkException($"Operation '{operation}' timed out after {timeoutMs}ms")
{
    public string Operation { get; } = operation;
    public int TimeoutMs { get; } = timeoutMs;
}

public class AuthenticationException(string message, string? authProfile = null) 
    : TestFrameworkException(message)
{
    public string? AuthProfile { get; } = authProfile;
}

public class ConfigurationException(string message, string? configKey = null) 
    : TestFrameworkException(message)
{
    public string? ConfigKey { get; } = configKey;
}
```

### Retry Policy

```csharp
public class RetryPolicy(ILogger logger)
{
    public async Task<T> ExecuteAsync<T>(
        Func<Task<T>> operation,
        int maxAttempts = 3,
        TimeSpan? delay = null)
    {
        delay ??= TimeSpan.FromSeconds(1);
        var attempts = 0;
        
        while (true)
        {
            attempts++;
            try
            {
                return await operation();
            }
            catch (Exception ex) when (attempts < maxAttempts)
            {
                logger.LogWarning(
                    "Operation failed on attempt {Attempt}/{MaxAttempts}. Retrying after {Delay}ms. Error: {Error}",
                    attempts, maxAttempts, delay.Value.TotalMilliseconds, ex.Message);
                
                await Task.Delay(delay.Value);
            }
        }
    }
}
```

### Error Context Capture

```csharp
public class ErrorContextCapture(IPage page, ILogger logger)
{
    public async Task<ErrorContext> CaptureAsync()
    {
        logger.LogInformation("Capturing error context");
        
        var context = new ErrorContext
        {
            Url = page.Url,
            Title = await page.TitleAsync(),
            Screenshot = await CaptureScreenshotAsync(),
            ConsoleMessages = await CaptureConsoleMessagesAsync(),
            NetworkActivity = await CaptureNetworkActivityAsync(),
            DomSnapshot = await CaptureDomSnapshotAsync()
        };
        
        return context;
    }
    
    private async Task<byte[]> CaptureScreenshotAsync()
    {
        try
        {
            return await page.ScreenshotAsync(new() { FullPage = true });
        }
        catch (Exception ex)
        {
            logger.LogWarning("Failed to capture screenshot: {Error}", ex.Message);
            return [];
        }
    }
}

public record ErrorContext
{
    public required string Url { get; init; }
    public required string Title { get; init; }
    public byte[] Screenshot { get; init; } = [];
    public List<string> ConsoleMessages { get; init; } = [];
    public List<string> NetworkActivity { get; init; } = [];
    public string? DomSnapshot { get; init; }
}
```

## Testing Strategy

### Dual Testing Approach

The framework employs a comprehensive testing strategy that combines **unit tests** and **property-based tests** to ensure correctness at all levels:

#### Unit Tests
Unit tests verify specific examples, edge cases, and integration points:

- **Configuration loading**: Test specific environment configurations
- **Page Object methods**: Test individual page interactions
- **API client methods**: Test specific API calls
- **Data builders**: Test builder pattern implementations
- **Error handling**: Test specific error scenarios
- **Edge cases**: Empty inputs, boundary values, null handling

**Example Unit Test:**
```csharp
[Test]
public async Task LoginPage_WithValidCredentials_ShouldNavigateToDashboard()
{
    // Arrange
    var loginPage = new LoginPage(_page, _logger);
    await loginPage.NavigateToAsync<LoginPage>("/login");
    
    // Act
    var dashboardPage = await loginPage
        .EnterEmailAsync("user@example.com")
        .EnterPasswordAsync("password123")
        .ClickLoginAsync();
    
    // Assert
    await dashboardPage.AssertOnDashboardAsync();
}
```

#### Property-Based Tests
Property-based tests verify universal properties across all inputs using randomized test data:

- **Isolation properties**: Test data isolation across parallel tests
- **Authentication state reuse**: Verify single login across multiple tests
- **Retry logic**: Verify retries work for any flaky operation
- **Data validation**: Verify builders create valid objects for any input
- **Idempotency**: Verify operations produce same result when repeated

**Property-Based Testing Configuration:**
- Minimum **100 iterations** per property test
- Use **CsCheck** or **FsCheck** for .NET property-based testing
- Each property test references its design document property number
- Tag format: `[Property("Feature: playwright-test-framework, Property 4: Test Data Isolation")]`

**Example Property-Based Test:**
```csharp
[Test]
[Property("Feature: playwright-test-framework, Property 4: Test Data Isolation")]
public void TestDataIsolation_ParallelTests_ShouldNotInterfere()
{
    Gen.Int.Array.Sample(testData =>
    {
        // Run two tests in parallel with different data
        var test1Task = Task.Run(() => ExecuteTestWithData(testData[0]));
        var test2Task = Task.Run(() => ExecuteTestWithData(testData[1]));
        
        Task.WaitAll(test1Task, test2Task);
        
        // Verify neither test saw the other's data
        Assert.That(test1Task.Result, Does.Not.Contain(testData[1]));
        Assert.That(test2Task.Result, Does.Not.Contain(testData[0]));
    }, iter: 100);
}
```

### Test Organization

Tests are organized by type and purpose:

```
tests/
├── Unit/                          # Fast, focused unit tests
│   ├── Configuration/
│   ├── PageObjects/
│   ├── Utilities/
│   └── Builders/
│
├── Integration/                   # Component integration tests
│   ├── Api/
│   ├── Database/
│   └── Authentication/
│
├── BDD/                          # Behavior-driven tests
│   ├── Features/
│   │   ├── Smoke/               # @smoke tagged scenarios
│   │   ├── Regression/          # @regression tagged scenarios
│   │   └── EndToEnd/            # @e2e tagged scenarios
│   └── StepDefinitions/
│
└── Properties/                   # Property-based tests
    ├── IsolationProperties.cs
    ├── AuthenticationProperties.cs
    └── DataValidationProperties.cs
```

### Test Execution Strategy

**Local Development:**
```bash
# Run all tests
dotnet test

# Run specific suite
dotnet test --filter "Category=Smoke"

# Run with specific browser
dotnet test -- Browser.Type=Firefox

# Run single test
dotnet test --filter "FullyQualifiedName~LoginTests.ValidCredentials"
```

**CI/CD Pipeline:**
```yaml
# .github/workflows/ci.yml
name: Test Automation CI

on: [push, pull_request]

jobs:
  test:
    runs-on: ubuntu-latest
    strategy:
      matrix:
        browser: [chromium, firefox, webkit]
        suite: [smoke, regression]
    
    steps:
      - uses: actions/checkout@v4
      
      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '9.0.x'
      
      - name: Install Playwright
        run: pwsh bin/Debug/net9.0/playwright.ps1 install --with-deps ${{ matrix.browser }}
      
      - name: Run Tests
        run: dotnet test --filter "Category=${{ matrix.suite }}" -- Browser.Type=${{ matrix.browser }}
      
      - name: Upload Test Results
        if: always()
        uses: actions/upload-artifact@v4
        with:
          name: test-results-${{ matrix.browser }}-${{ matrix.suite }}
          path: TestResults/
```

## Kiro Rules and AI Assistance

### Kiro Rules Structure

Kiro rules are stored in `.kiro/steering/` and provide educational guidance:

#### 1. C# Best Practices Rule

**File:** `.kiro/steering/csharp-best-practices.md`

```markdown
# C# 13 and .NET 9 Best Practices

## Why We Use Primary Constructors

**What:** Primary constructors allow you to declare constructor parameters directly in the class declaration.

**Why:** Reduces boilerplate code and makes dependencies explicit.

**Example:**
```csharp
// ❌ Old way (C# 11 and earlier)
public class LoginPage
{
    private readonly IPage _page;
    private readonly ILogger _logger;
    
    public LoginPage(IPage page, ILogger logger)
    {
        _page = page;
        _logger = logger;
    }
}

// ✅ New way (C# 13)
public class LoginPage(IPage page, ILogger logger)
{
    // Parameters automatically become private fields
    // No need for explicit field declarations or assignments
}
```

## Why We Use Collection Expressions

**What:** Collection expressions provide a concise syntax for creating collections.

**Why:** More readable, less verbose, and works with any collection type.

**Example:**
```csharp
// ❌ Old way
string[] browsers = new string[] { "chromium", "firefox", "webkit" };
List<int> numbers = new List<int> { 1, 2, 3 };

// ✅ New way (C# 13)
string[] browsers = ["chromium", "firefox", "webkit"];
List<int> numbers = [1, 2, 3];
```

## Why We Use Record Types

**What:** Records are immutable reference types optimized for data.

**Why:** Value-based equality, immutability by default, concise syntax.

**Example:**
```csharp
// ✅ Record for configuration
public record BrowserOptions
{
    public bool Headless { get; init; } = true;
    public int SlowMo { get; init; } = 0;
    public string[] Args { get; init; } = [];
}

// Usage - immutable by default
var options = new BrowserOptions { Headless = false };
// options.Headless = true; // ❌ Compile error - init-only property
```

## Why We Use Async/Await

**What:** Async/await enables non-blocking asynchronous operations.

**Why:** UI automation involves lots of waiting (page loads, element visibility). Async prevents blocking the thread.

**Example:**
```csharp
// ✅ Async method
public async Task<LoginPage> EnterEmailAsync(string email)
{
    await EmailInput.FillAsync(email);  // Doesn't block thread while typing
    return this;
}

// ❌ Don't do this
public LoginPage EnterEmail(string email)
{
    EmailInput.FillAsync(email).Wait();  // Blocks thread, can cause deadlocks
    return this;
}
```
```

#### 2. Page Object Model Rule

**File:** `.kiro/steering/page-object-model.md`

```markdown
# Page Object Model Pattern

## Why We Use Page Objects

**What:** Page Objects encapsulate page-specific locators and actions in reusable classes.

**Why:** 
- **Maintainability:** UI changes only require updates in one place
- **Reusability:** Page Objects can be used across multiple tests
- **Readability:** Tests read like user actions, not technical details

## Structure

```
PageObjects/
├── Base/
│   └── BasePage.cs          # Common functionality
├── Pages/
│   ├── LoginPage.cs         # Full page objects
│   └── DashboardPage.cs
└── Components/
    └── NavigationComponent.cs  # Reusable components
```

## Best Practices

### 1. Locators as Properties

**Why:** Lazy evaluation, always fresh locators

```csharp
// ✅ Good - Property
private ILocator EmailInput => Page.GetByLabel("Email");

// ❌ Bad - Field (evaluated once)
private ILocator EmailInput = Page.GetByLabel("Email");
```

### 2. Methods Return Page Objects (Fluent Interface)

**Why:** Enables method chaining, clear navigation flow

```csharp
// ✅ Good - Fluent interface
public async Task<LoginPage> EnterEmailAsync(string email)
{
    await EmailInput.FillAsync(email);
    return this;  // Return this for chaining
}

// Usage
await loginPage
    .EnterEmailAsync("user@example.com")
    .EnterPasswordAsync("password")
    .ClickLoginAsync();  // Returns DashboardPage
```

### 3. Use Playwright's Recommended Locators

**Priority Order:**
1. **Role** - `Page.GetByRole(AriaRole.Button, new() { Name = "Submit" })`
2. **Label** - `Page.GetByLabel("Email")`
3. **Text** - `Page.GetByText("Welcome")`
4. **TestId** - `Page.GetByTestId("submit-button")`
5. **CSS/XPath** - Last resort only

**Why:** Role-based locators are resilient to DOM changes and double as accessibility checks.
```

#### 3. BDD Guidelines Rule

**File:** `.kiro/steering/bdd-guidelines.md`

```markdown
# BDD with Reqnroll Guidelines

## Atomic Scenario Principle

**Rule:** Each scenario should test ONE behavior

### ✅ Good - Atomic Scenarios

```gherkin
@smoke @login
Scenario: Successful login with valid credentials
  Given I am on the login page
  When I enter valid credentials
  And I click the login button
  Then I should see the dashboard

@smoke @login
Scenario: Failed login with invalid password
  Given I am on the login page
  When I enter valid email
  And I enter invalid password
  And I click the login button
  Then I should see error message "Invalid credentials"
```

### ❌ Bad - Multiple Behaviors in One Scenario

```gherkin
Scenario: Login functionality
  Given I am on the login page
  When I enter valid credentials
  Then I should see the dashboard
  When I logout
  Then I should see the login page
  When I enter invalid credentials
  Then I should see an error
```

**Why Bad:** Tests multiple behaviors (login, logout, error handling). If logout fails, we don't test error handling.

## Use Scenario Outlines for Data Variations

### ✅ Good - Scenario Outline

```gherkin
@data-driven
Scenario Outline: Login with different user roles
  Given I am on the login page
  When I login as "<role>" user
  Then I should see "<dashboard>" dashboard

  Examples:
    | role  | dashboard |
    | admin | Admin     |
    | user  | User      |
    | guest | Guest     |
```

### ❌ Bad - Duplicate Scenarios

```gherkin
Scenario: Admin login
  When I login as "admin" user
  Then I should see "Admin" dashboard

Scenario: User login
  When I login as "user" user
  Then I should see "User" dashboard
```

**Why Bad:** Violates DRY principle. Use scenario outline instead.

## Background for Common Setup

```gherkin
Feature: User Management

  Background:
    Given the application is running
    And I am logged in as admin
    And I am on the users page

  Scenario: Create new user
    When I click "Add User"
    ...

  Scenario: Delete existing user
    When I select user "John Doe"
    ...
```

**Why:** Avoids repeating common setup steps in every scenario.
```

### Kiro Skills

#### Test Design Validator Skill

**File:** `.kiro/skills/test-design-validator.md`

```markdown
# Test Design Validator Skill

## Purpose
Validates that new test scenarios follow atomic test principles and don't violate established patterns.

## Activation
Automatically activated when creating new test scenarios or feature files.

## Validation Rules

### 1. Atomic Test Principle
**Check:** Does the scenario test only ONE behavior?

**Detection:**
- Count assertions in Then steps
- Check for multiple When steps with different actions
- Look for And/But steps that introduce new behaviors

**Example Violation:**
```gherkin
Scenario: User management
  When I create a new user
  Then the user should exist
  When I update the user
  Then the user should be updated
  When I delete the user
  Then the user should be deleted
```

**Recommendation:**
```
This scenario tests 3 behaviors (create, update, delete).
Split into 3 atomic scenarios:
1. "Create new user"
2. "Update existing user"
3. "Delete existing user"
```

### 2. Duplicate Coverage Detection
**Check:** Does an existing scenario already test this behavior?

**Detection:**
- Analyze Given-When-Then structure
- Compare test intent and assertions
- Check for similar step patterns

**Example:**
```
New scenario: "User can login with email"
Existing scenario: "Successful login with valid credentials"

Recommendation: These scenarios test the same behavior.
Consider reusing the existing scenario or adding this as
an example to a scenario outline.
```

### 3. Naming Convention
**Check:** Does the scenario name clearly describe the single behavior?

**Pattern:** `<Actor> <Action> <Expected Result>`

**Examples:**
- ✅ "User can reset password with valid email"
- ✅ "Admin can delete user account"
- ❌ "Login functionality" (too vague)
- ❌ "Test user management" (not behavior-focused)
```

#### Code Quality Validator Skill

**File:** `.kiro/skills/code-quality-validator.md`

```markdown
# Code Quality Validator Skill

## Purpose
Enforces DRY principles and OO design in both test scenarios and test code.

## Activation
Automatically activated when writing or modifying test code.

## Validation Rules

### 1. Scenario Duplication Detection

**Check:** Are there duplicate or overlapping scenarios?

**Detection:**
- Compare Given-When-Then steps across feature files
- Identify scenarios with >80% step similarity
- Check for scenarios that could be combined into scenario outlines

**Example Violation:**
```gherkin
# File: login.feature
Scenario: Login with email
  When I enter email "user@test.com"
  And I enter password "pass123"
  Then I should be logged in

# File: authentication.feature
Scenario: User authentication
  When I enter email "user@test.com"
  And I enter password "pass123"
  Then I should be logged in
```

**Recommendation:**
```
These scenarios are duplicates. Keep one and delete the other.
Suggested location: login.feature (more specific feature name)
```

### 2. Code Duplication Detection

**Check:** Is there repeated code that should be extracted?

**Detection:**
- Identify repeated locator definitions
- Find repeated step definition logic
- Detect repeated test data setup

**Example Violation:**
```csharp
// In LoginSteps.cs
[When(@"I enter email ""(.*)""")]
public async Task EnterEmail(string email)
{
    await _page.GetByLabel("Email").FillAsync(email);
}

// In RegistrationSteps.cs
[When(@"I fill in email ""(.*)""")]
public async Task FillEmail(string email)
{
    await _page.GetByLabel("Email").FillAsync(email);
}
```

**Recommendation:**
```
Duplicate locator: Page.GetByLabel("Email")
Extract to LoginPage.EmailInput property.

Duplicate step logic: Both steps do the same thing.
Consolidate into one shared step definition or reuse LoginPage.
```

### 3. Page Object Reuse

**Check:** Are new tests creating duplicate locators instead of using Page Objects?

**Detection:**
- Scan step definitions for inline locators
- Check if equivalent Page Object already exists
- Verify Page Objects are being imported and used

**Example Violation:**
```csharp
[When(@"I click login")]
public async Task ClickLogin()
{
    // ❌ Inline locator instead of using LoginPage
    await _page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync();
}
```

**Recommendation:**
```
LoginPage already defines this locator.
Use: await _loginPage.ClickLoginAsync();

This improves maintainability and follows the Page Object pattern.
```

### 4. Builder Pattern for Test Data

**Check:** Is test data being created inline repeatedly?

**Detection:**
- Find repeated object initialization code
- Identify complex object creation in multiple places
- Check for missing builder classes

**Example Violation:**
```csharp
// In multiple test files
var user = new User
{
    Email = "test@example.com",
    FirstName = "Test",
    LastName = "User",
    CreatedAt = DateTime.UtcNow
};
```

**Recommendation:**
```
This user creation pattern appears in 5 test files.
Create a UserBuilder class:

var user = new UserBuilder()
    .WithEmail("test@example.com")
    .WithName("Test", "User")
    .Build();
```
```

## MCP Server Integration

### Configuration

**File:** `.kiro/settings/mcp.json`

```json
{
  "mcpServers": {
    "playwright-docs": {
      "command": "uvx",
      "args": ["playwright-mcp-server"],
      "env": {
        "FASTMCP_LOG_LEVEL": "ERROR"
      },
      "disabled": false,
      "autoApprove": ["search_docs", "get_api_reference"]
    },
    "chrome-devtools": {
      "command": "uvx",
      "args": ["chrome-devtools-mcp"],
      "env": {
        "CHROME_PATH": "/usr/bin/google-chrome"
      },
      "disabled": false,
      "autoApprove": ["inspect_element", "get_locator"]
    }
  }
}
```

### Usage Examples

**1. AI-Assisted Locator Generation:**
```
User: "I need to click the submit button on the login form"

Kiro (using chrome-devtools MCP):
1. Inspects the page
2. Identifies the button element
3. Suggests best locator: Page.GetByRole(AriaRole.Button, new() { Name = "Submit" })
4. Explains why this locator is resilient
```

**2. Playwright Documentation Access:**
```
User: "How do I handle file uploads in Playwright?"

Kiro (using playwright-docs MCP):
1. Searches Playwright documentation
2. Provides code example with explanation
3. Links to official docs for more details
```

## Demo Applications

### E-Commerce Demo App

**Location:** `demo/DemoApp.Web/`

**Features:**
- Product catalog with search and filtering
- Shopping cart functionality
- User registration and login
- Checkout process with mock payment
- Order history

**Purpose:** Demonstrates all framework capabilities with realistic scenarios

**Running Locally:**
```bash
cd demo/DemoApp.Web
dotnet run
# App runs on https://localhost:5001
```

### API Demo App

**Location:** `demo/DemoApp.Api/`

**Features:**
- RESTful API with CRUD operations
- JWT authentication
- Swagger/OpenAPI documentation
- Rate limiting
- Error handling

**Running Locally:**
```bash
cd demo/DemoApp.Api
dotnet run
# API runs on https://localhost:5002
# Swagger UI: https://localhost:5002/swagger
```

### Example Test Suite

**Location:** `tests/PlaywrightTestFramework.Tests.Demo/`

Includes complete example tests demonstrating:
- Page Object Model usage
- BDD scenarios with Reqnroll
- API testing
- Database testing
- Data-driven tests
- Parallel execution
- Authentication state reuse
- Mocking and stubbing

## Summary

This design provides a comprehensive, modern test automation framework that:

1. **Follows Best Practices**: Page Object Model, BDD, atomic tests, DRY principles
2. **Uses Modern C#**: C# 13 features, .NET 9, async/await, records, primary constructors
3. **Supports Multiple Test Types**: UI, API, Database, Visual, Accessibility
4. **Optimizes Performance**: Parallel execution, auth state reuse, efficient CI/CD
5. **Provides AI Assistance**: Kiro skills enforce patterns, MCP servers aid development
6. **Enables Learning**: Comprehensive documentation, examples, and educational Kiro rules
7. **Ensures Quality**: Property-based testing, code quality tools, comprehensive error handling

The framework is designed to be both powerful for experienced engineers and educational for developers new to C# and test automation.
