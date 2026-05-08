# Test Data Management - Quick Start Guide

## Overview

The Test Data Management module solves the critical pain points of test data:
- ✅ **No shared data** - Every test gets unique data
- ✅ **Automatic cleanup** - No manual teardown needed
- ✅ **Reproducible** - Optional seed for deterministic generation
- ✅ **Type-safe** - Strongly-typed models with validation
- ✅ **Fluent API** - Intuitive builder pattern

## 5-Minute Quick Start

### 1. Basic Setup

```csharp
using PlaywrightTestFramework.Data;
using PlaywrightTestFramework.Data.Configuration;
using PlaywrightTestFramework.Data.Cleanup;

// Configure options
var options = new DataOptions
{
    UseUniqueIdentifiers = true,
    EnableAutoCleanup = true,
    TrackGeneratedData = true
};

// Create cleanup manager
var cleanup = new TestDataCleanup(options, logger);

// Create factory
await using var factory = new TestDataFactory(options, cleanup, logger);
```

### 2. Generate Test Users

```csharp
// Single user
var user = factory.CreateUser();
Console.WriteLine($"Username: {user.Username}");
Console.WriteLine($"Email: {user.Email}");
Console.WriteLine($"Password: {user.Password}");

// Admin user
var admin = factory.CreateUser(b => b.AsAdmin());

// Multiple users
var users = factory.CreateUsers(10);

// Custom configuration
var premiumUser = factory.CreateUser(b => b
    .WithRole("Premium")
    .WithEmailDomain("premium.example.com")
    .WithActiveStatus(true));
```

### 3. Generate Test Products

```csharp
// Single product
var product = factory.CreateProduct();

// In-stock products
var products = factory.CreateProducts(5, b => b
    .WithCategory("Electronics")
    .WithPriceRange(10.00m, 100.00m)
    .InStock());

// Out-of-stock product
var outOfStock = factory.CreateProduct(b => b.OutOfStock());
```

### 4. Automatic Cleanup

```csharp
[Test]
public async Task MyTest()
{
    // Factory automatically cleans up on disposal
    await using var factory = new TestDataFactory(options, cleanup, logger);
    
    var user = factory.CreateUser();
    var product = factory.CreateProduct();
    
    // Use data in test...
    
    // Cleanup happens automatically here
}
```

## Common Patterns

### Pattern 1: Test Fixture with Factory

```csharp
[TestFixture]
public class UserTests
{
    private TestDataFactory _factory = null!;
    private DataOptions _options = null!;
    private ITestDataCleanup _cleanup = null!;

    [OneTimeSetUp]
    public void OneTimeSetup()
    {
        _options = new DataOptions();
        _cleanup = new TestDataCleanup(_options, logger);
    }

    [SetUp]
    public void Setup()
    {
        _factory = new TestDataFactory(_options, _cleanup, logger);
    }

    [TearDown]
    public async Task TearDown()
    {
        await _factory.DisposeAsync();
    }

    [Test]
    public async Task LoginTest()
    {
        var user = _factory.CreateUser();
        
        await page.GotoAsync("/login");
        await page.Locator("#username").FillAsync(user.Username);
        await page.Locator("#password").FillAsync(user.Password);
        await page.Locator("button[type='submit']").ClickAsync();
        
        await Expect(page.Locator(".welcome")).ToContainTextAsync(user.FullName);
    }
}
```

### Pattern 2: BDD Step Definitions

```csharp
[Binding]
public class UserSteps : IAsyncDisposable
{
    private readonly TestDataFactory _factory;
    private TestUser? _currentUser;

    public UserSteps()
    {
        var options = new DataOptions();
        var cleanup = new TestDataCleanup(options, logger);
        _factory = new TestDataFactory(options, cleanup, logger);
    }

    [Given(@"a new user account")]
    public void GivenANewUserAccount()
    {
        _currentUser = _factory.CreateUser();
    }

    [Given(@"an admin user account")]
    public void GivenAnAdminUserAccount()
    {
        _currentUser = _factory.CreateUser(b => b.AsAdmin());
    }

    [When(@"the user logs in")]
    public async Task WhenTheUserLogsIn(IPage page)
    {
        await page.GotoAsync("/login");
        await page.Locator("#username").FillAsync(_currentUser!.Username);
        await page.Locator("#password").FillAsync(_currentUser.Password);
        await page.Locator("button[type='submit']").ClickAsync();
    }

    public async ValueTask DisposeAsync()
    {
        await _factory.DisposeAsync();
    }
}
```

### Pattern 3: Manual Cleanup Control

```csharp
[Test]
public async Task TestWithManualCleanup()
{
    await using var factory = new TestDataFactory(options, cleanup, logger);
    
    // Generate data
    var users = factory.CreateUsers(100);
    
    // Check tracked count
    var count = factory.Cleanup.GetTrackedCount();
    Console.WriteLine($"Tracking {count} items");
    
    // Clean up specific type
    await factory.Cleanup.CleanupByTypeAsync("TestUser");
    
    // Clean up old data (older than 1 hour)
    await factory.Cleanup.CleanupOldDataAsync(TimeSpan.FromHours(1));
}
```

### Pattern 4: Reproducible Tests

```csharp
// Use fixed seed for reproducible data
var options = new DataOptions
{
    Seed = 12345,  // Same seed = same data every time
    UseUniqueIdentifiers = false  // Disable timestamps
};

await using var factory = new TestDataFactory(options, cleanup, logger);

// These will generate the same data every time
var user1 = factory.CreateUser();
var user2 = factory.CreateUser();
```

### Pattern 5: Custom Builder

```csharp
public class TestOrderBuilder : BaseTestDataBuilder<TestOrder>
{
    private TestUser? _user;
    private List<TestProduct>? _products;

    public TestOrderBuilder(DataOptions options, ILogger? logger = null)
        : base(options, logger)
    {
    }

    protected override Faker<TestOrder> CreateFaker()
    {
        var faker = new Faker<TestOrder>(Locale);
        
        if (Seed.HasValue)
        {
            faker.UseSeed(Seed.Value);
        }

        return faker
            .RuleFor(o => o.Id, f => GenerateUniqueId("TEST-ORD-"))
            .RuleFor(o => o.OrderNumber, f => f.Random.AlphaNumeric(10))
            .RuleFor(o => o.UserId, f => _user?.Id ?? f.Random.Guid().ToString())
            .RuleFor(o => o.Items, f => _products ?? [])
            .RuleFor(o => o.Total, (f, o) => o.Items.Sum(i => i.Price))
            .RuleFor(o => o.Status, f => f.PickRandom("Pending", "Completed"))
            .RuleFor(o => o.CreatedAt, f => DateTime.UtcNow);
    }

    public TestOrderBuilder ForUser(TestUser user)
    {
        _user = user;
        Faker = CreateFaker();
        return this;
    }

    public TestOrderBuilder WithProducts(List<TestProduct> products)
    {
        _products = products;
        Faker = CreateFaker();
        return this;
    }
}

// Usage
var user = factory.CreateUser();
var products = factory.CreateProducts(3).ToList();

var orderBuilder = new TestOrderBuilder(options);
var order = orderBuilder
    .ForUser(user)
    .WithProducts(products)
    .Build();
```

## Configuration Options

### appsettings.json

```json
{
  "Data": {
    "Locale": "en_US",
    "Seed": null,
    "EnableAutoCleanup": true,
    "CleanupTimeoutMs": 10000,
    "MaxDataAgeHours": 24,
    "UseUniqueIdentifiers": true,
    "DefaultPassword": "Test@1234",
    "TrackGeneratedData": true,
    "BatchSize": 100
  }
}
```

### Configuration from IConfiguration

```csharp
var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .AddEnvironmentVariables()
    .Build();

var options = configuration
    .GetSection(GlobalConstants.ConfigSections.Data)
    .Get<DataOptions>() ?? new();
```

## Available Builders

### TestUserBuilder

```csharp
var user = factory.CreateUser(b => b
    .AsAdmin()                              // Set role to Admin
    .AsGuest()                              // Set role to Guest
    .WithRole("Premium")                    // Custom role
    .WithActiveStatus(true)                 // Set active status
    .WithEmailDomain("example.com")         // Custom email domain
);
```

### TestProductBuilder

```csharp
var product = factory.CreateProduct(b => b
    .WithCategory("Electronics")            // Set category
    .WithPriceRange(10.00m, 100.00m)       // Set price range
    .InStock()                              // Ensure in stock
    .OutOfStock()                           // Ensure out of stock
);
```

## Cleanup Strategies

### Strategy 1: Automatic (Recommended)

```csharp
await using var factory = new TestDataFactory(options, cleanup, logger);
// Cleanup happens automatically on disposal
```

### Strategy 2: Manual by Type

```csharp
await factory.Cleanup.CleanupByTypeAsync("TestUser");
await factory.Cleanup.CleanupByTypeAsync("TestProduct");
```

### Strategy 3: Time-Based

```csharp
// Clean up data older than 24 hours
await factory.Cleanup.CleanupOldDataAsync(TimeSpan.FromHours(24));
```

### Strategy 4: Explicit All

```csharp
await factory.Cleanup.CleanupAllAsync();
```

## Best Practices

### ✅ DO

1. **Use `await using` for automatic cleanup**
   ```csharp
   await using var factory = new TestDataFactory(options, cleanup, logger);
   ```

2. **Enable unique identifiers for test isolation**
   ```csharp
   var options = new DataOptions { UseUniqueIdentifiers = true };
   ```

3. **Use fluent API for readable configuration**
   ```csharp
   var admin = factory.CreateUser(b => b.AsAdmin().WithEmailDomain("admin.com"));
   ```

4. **Create custom builders for domain-specific data**
   ```csharp
   public class TestOrderBuilder : BaseTestDataBuilder<TestOrder> { }
   ```

5. **Track generated data for cleanup**
   ```csharp
   factory.Cleanup.Track(customId, "CustomType");
   ```

### ❌ DON'T

1. **Don't share test data between tests**
   ```csharp
   // BAD - shared static data
   private static TestUser _sharedUser = factory.CreateUser();
   ```

2. **Don't forget to dispose factory**
   ```csharp
   // BAD - no disposal
   var factory = new TestDataFactory(options, cleanup, logger);
   // ... use factory
   // Missing: await factory.DisposeAsync();
   ```

3. **Don't hardcode test data**
   ```csharp
   // BAD - hardcoded
   var user = new TestUser { Username = "testuser", Email = "test@example.com" };
   
   // GOOD - generated
   var user = factory.CreateUser();
   ```

4. **Don't disable cleanup in CI/CD**
   ```csharp
   // BAD - leaves test data behind
   var options = new DataOptions { EnableAutoCleanup = false };
   ```

5. **Don't generate excessive data unnecessarily**
   ```csharp
   // BAD - too much data
   var users = factory.CreateUsers(10000);  // Do you really need 10k users?
   ```

## Troubleshooting

### Issue: "Data not being cleaned up"

**Cause**: Factory not disposed properly or cleanup disabled.

**Solution**:
```csharp
// Ensure using await using
await using var factory = new TestDataFactory(options, cleanup, logger);

// Or explicit disposal
try
{
    var factory = new TestDataFactory(options, cleanup, logger);
    // ... use factory
}
finally
{
    await factory.DisposeAsync();
}

// Check configuration
var options = new DataOptions { EnableAutoCleanup = true };
```

### Issue: "Duplicate data errors"

**Cause**: Unique identifiers disabled or seed causing collisions.

**Solution**:
```csharp
var options = new DataOptions
{
    UseUniqueIdentifiers = true,  // Enable unique IDs
    Seed = null  // Use random seed
};
```

### Issue: "Tests not reproducible"

**Cause**: Random seed used for data generation.

**Solution**:
```csharp
var options = new DataOptions
{
    Seed = 12345,  // Fixed seed for reproducibility
    UseUniqueIdentifiers = false  // Disable timestamps
};
```

### Issue: "Cleanup timeout"

**Cause**: Too much data or slow cleanup operations.

**Solution**:
```csharp
var options = new DataOptions
{
    CleanupTimeoutMs = 60000,  // Increase timeout
    BatchSize = 50  // Reduce batch size
};
```

## Integration Examples

### With Dependency Injection

```csharp
services.AddSingleton<DataOptions>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    return config.GetSection("Data").Get<DataOptions>() ?? new();
});

services.AddScoped<ITestDataCleanup, TestDataCleanup>();
services.AddScoped<TestDataFactory>();
```

### With NUnit

```csharp
[TestFixture]
public class MyTests
{
    private TestDataFactory _factory = null!;

    [SetUp]
    public void Setup()
    {
        var options = new DataOptions();
        var cleanup = new TestDataCleanup(options, logger);
        _factory = new TestDataFactory(options, cleanup, logger);
    }

    [TearDown]
    public async Task TearDown()
    {
        await _factory.DisposeAsync();
    }
}
```

### With xUnit

```csharp
public class MyTests : IAsyncLifetime
{
    private TestDataFactory _factory = null!;

    public Task InitializeAsync()
    {
        var options = new DataOptions();
        var cleanup = new TestDataCleanup(options, logger);
        _factory = new TestDataFactory(options, cleanup, logger);
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        await _factory.DisposeAsync();
    }
}
```

## Next Steps

1. **Read the full documentation**: `src/PlaywrightTestFramework.Data/README.md`
2. **Review pain points**: `.kiro/PLAYWRIGHT-PAIN-POINTS.md` (Section 7: Test Data Management)
3. **Create custom builders**: Extend `BaseTestDataBuilder<T>` for your domain
4. **Configure for your environment**: Update `appsettings.Data.json`
5. **Integrate with tests**: Add to your test fixtures and step definitions

## See Also

- `src/PlaywrightTestFramework.Data/README.md` - Full module documentation
- `.kiro/PLAYWRIGHT-PAIN-POINTS.md` - Test data pain points analysis
- `src/PlaywrightTestFramework.Data/Constants/DataConstants.cs` - All constants
- `src/PlaywrightTestFramework.Data/Configuration/DataOptions.cs` - Configuration options
