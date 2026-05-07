# PlaywrightTestFramework.Data

## Purpose
Provides comprehensive test data management, generation, database seeding, and Testcontainers integration for integration tests. Solves test data pain points including shared data, data pollution, manual cleanup, and database setup complexity.

## Key Components

### Test Data Generation
- **TestDataFactory**: Centralized factory for creating test data builders with cleanup tracking
- **TestUserBuilder**: Fluent builder for generating realistic test users with roles and attributes
- **TestProductBuilder**: Fluent builder for generating test products with categories and pricing
- **BaseTestDataBuilder**: Abstract base class for custom test data builders

### Database Management
- **ITestDatabase**: Interface for test database operations (initialize, seed, clear, reset)
- **TestDatabaseFactory**: Factory for creating test databases with Testcontainers
- **SqlServerTestDatabase**: SQL Server implementation with Testcontainers
- **PostgreSqlTestDatabase**: PostgreSQL implementation with Testcontainers
- **MySqlTestDatabase**: MySQL implementation with Testcontainers
- **SqliteTestDatabase**: SQLite file-based implementation
- **InMemoryTestDatabase**: Fast in-memory implementation for unit tests

### Data Seeding
- **ITestDataSeeder**: Interface for seeding test data into databases
- **TestDataSeeder**: SQL-based seeder for raw SQL execution
- **EfCoreTestDataSeeder**: Entity Framework Core-based seeder with ORM integration
- **TestDataSeederFactory**: Factory for creating appropriate seeders based on database provider
- **TestDbContext**: EF Core DbContext for test data operations

### Cleanup Management
- **ITestDataCleanup**: Interface for tracking and cleaning up test data
- **TestDataCleanup**: Manages automatic cleanup of generated test data

### Models
- **TestUser**: Represents a test user with authentication details
- **TestProduct**: Represents a test product with pricing and inventory

## Features

✅ **Testcontainers Integration** - Real databases (SQL Server, PostgreSQL, MySQL) in Docker
✅ **Multiple Database Providers** - SQL Server, PostgreSQL, MySQL, SQLite, In-Memory
✅ **Entity Framework Core** - Full ORM support with migrations and queries
✅ **Database Snapshots** - Fast test isolation without re-seeding
✅ **Unique Test Data** - Every test gets unique data to prevent interference
✅ **Automatic Cleanup** - Tracks and cleans up test data automatically
✅ **Fluent API** - Intuitive builder pattern for data generation
✅ **Reproducible Data** - Optional seed for deterministic generation
✅ **Batch Operations** - Efficient bulk data generation and cleanup
✅ **SQL Seed Scripts** - Execute SQL files for schema and data setup
✅ **Type Safety** - Strongly-typed models with validation
✅ **Extensible** - Easy to create custom builders and seeders

## Configuration

### Data Generation Options
```json
{
  "Data": {
    "Locale": "en_US",
    "Seed": 12345,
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

### Database Options
```json
{
  "Database": {
    "Provider": "SqlServer",
    "DatabaseName": "TestDatabase",
    "Username": "testuser",
    "Password": "Test@1234!",
    "AutoSeed": true,
    "AutoClear": true,
    "EnableSnapshots": true,
    "SeedScriptsPath": "SeedScripts",
    "CommandTimeoutSeconds": 30,
    "LogSqlCommands": false
  }
}
```

## Usage Examples

### Basic Test Data Generation
```csharp
// Create test data factory
var options = new DataOptions { Seed = 12345 };
var cleanup = new TestDataCleanup(options, logger);
await using var dataFactory = new TestDataFactory(options, cleanup, logger);

// Generate single user
var user = dataFactory.CreateUser(builder => builder
    .AsAdmin()
    .WithEmailDomain("example.com"));

// Generate multiple products
var products = dataFactory.CreateProducts(10, builder => builder
    .WithCategory("Electronics")
    .WithPriceRange(50m, 500m)
    .InStock());

// Cleanup is automatic on dispose
```

### Database Setup with Testcontainers
```csharp
// Configure database
var dbOptions = new DatabaseOptions
{
    Provider = "SqlServer",
    DatabaseName = "TestDb",
    AutoSeed = true,
    SeedScriptsPath = "SeedScripts"
};

// Create database with Testcontainers
var dbFactory = new TestDatabaseFactory(dbOptions, logger);
await using var database = await dbFactory.CreateAsync();

// Initialize schema
await database.InitializeAsync();

// Use connection string in tests
var connectionString = database.ConnectionString;
```

### Data Seeding
```csharp
// Create seeder
var seederFactory = new TestDataSeederFactory(dataFactory, dataOptions, logger);
var seeder = seederFactory.CreateSeeder(database, dbOptions);

// Seed default data
await seeder.SeedAsync();

// Seed specific counts
await seeder.SeedUsersAsync(50);
await seeder.SeedProductsAsync(200);

// Custom seeding
await seeder.SeedCustomAsync(async factory =>
{
    var admins = factory.CreateUsers(5, builder => builder.AsAdmin());
    var premiumProducts = factory.CreateProducts(20, builder =>
        builder.WithCategory("Premium").WithPriceRange(100m, 1000m));
});

// Get seeded data
var seededData = seeder.GetSeededData();
Console.WriteLine($"Seeded {seededData.Users.Count} users");
```

### Database Snapshots (Fast Test Isolation)
```csharp
// Enable snapshots in configuration
var dbOptions = new DatabaseOptions
{
    Provider = "SqlServer",
    EnableSnapshots = true
};

await using var database = await dbFactory.CreateAsync();
await database.InitializeAsync();
await database.SeedAsync();

// Create snapshot of clean state
await database.CreateSnapshotAsync("clean-state");

// Run tests that modify data...
// ... test code here ...

// Restore to clean state (faster than re-seeding)
await database.RestoreSnapshotAsync("clean-state");
```

### Multiple Database Providers
```csharp
// SQL Server with Testcontainers
var sqlServerDb = await new TestDatabaseFactory(
    new DatabaseOptions { Provider = "SqlServer" },
    logger).CreateAsync();

// PostgreSQL with Testcontainers
var postgresDb = await new TestDatabaseFactory(
    new DatabaseOptions { Provider = "PostgreSQL" },
    logger).CreateAsync();

// In-Memory (fastest for unit tests)
var inMemoryDb = await new TestDatabaseFactory(
    new DatabaseOptions { Provider = "InMemory" },
    logger).CreateAsync();
```

### EF Core Integration
```csharp
// Create EF Core seeder
var seeder = seederFactory.CreateEfCoreSeeder(database);

// Seed with EF Core
await seeder.SeedAsync();

// Query seeded data
if (seeder is EfCoreTestDataSeeder efSeeder)
{
    var user = await efSeeder.GetUserByUsernameAsync("testuser-john");
    var product = await efSeeder.GetProductBySkuAsync("SKU-12345");
}
```

### Integration Test Example
```csharp
[TestFixture]
public class DatabaseTests
{
    private ITestDatabase _database = null!;
    private TestDataFactory _dataFactory = null!;
    private ITestDataSeeder _seeder = null!;

    [SetUp]
    public async Task SetUp()
    {
        var dbOptions = new DatabaseOptions { Provider = "InMemory" };
        var dataOptions = new DataOptions { Seed = 12345 };

        var dbFactory = new TestDatabaseFactory(dbOptions, logger);
        _database = await dbFactory.CreateAsync();
        await _database.InitializeAsync();

        var cleanup = new TestDataCleanup(dataOptions, logger);
        _dataFactory = new TestDataFactory(dataOptions, cleanup, logger);

        var seederFactory = new TestDataSeederFactory(_dataFactory, dataOptions, logger);
        _seeder = seederFactory.CreateSeeder(_database, dbOptions);
    }

    [TearDown]
    public async Task TearDown()
    {
        await _dataFactory.DisposeAsync();
        await _database.DisposeAsync();
    }

    [Test]
    public async Task ShouldSeedAndQueryUsers()
    {
        // Arrange
        await _seeder.SeedUsersAsync(10);

        // Act
        var seededData = _seeder.GetSeededData();

        // Assert
        seededData.Users.Should().HaveCount(10);
    }
}
```

## Constants

Module-specific constants are defined in `Constants/DataConstants.cs`:
- **Defaults**: Locale, seed, collection sizes
- **TestUsers**: Default password, roles
- **Prefixes**: Test data identification prefixes
- **Cleanup**: Timeouts, batch sizes
- **Validation**: Regex patterns
- **Database**: Provider names, defaults, timeouts
- **SeedData**: Default counts, version

## Seed Scripts
SQL seed scripts in `SeedScripts/` directory:
- `01_CreateTables.sql` - Creates Users and Products tables
- Additional scripts executed in alphabetical order

## Dependencies
- PlaywrightTestFramework.Core
- Bogus (realistic data generation)
- Testcontainers (SQL Server, PostgreSQL, MySQL)
- Entity Framework Core (InMemory, SqlServer, Sqlite, Npgsql, Pomelo.MySql)
- Microsoft.Data.SqlClient
- Npgsql
- MySqlConnector
- Microsoft.Data.Sqlite

## Best Practices

### ✅ DO
- Use In-Memory database for fast unit tests
- Use Testcontainers for integration tests with real databases
- Enable `UseUniqueIdentifiers` to avoid data conflicts
- Set fixed `Seed` for reproducible tests
- Use database snapshots for fast test isolation
- Dispose factories and databases properly with `await using`
- Leverage EF Core seeder for ORM integration

### ❌ DON'T
- Share test data between tests
- Hardcode test data in tests
- Forget to clean up test data
- Use production databases for tests
- Create excessive test data unnecessarily
- Skip database disposal (causes container leaks)

## Examples
See `Examples/DatabaseSeedingExample.cs` for comprehensive usage examples.

## Integration Tests
See `tests/PlaywrightTestFramework.Tests.Integration/Data/DatabaseSeedingTests.cs` for test examples.

## See Also
- `.kiro/TESTCONTAINERS-SUMMARY.md` - Testcontainers overview
- `.kiro/TESTCONTAINERS-QUICK-START.md` - Quick start guide
- `.kiro/TEST-DATA-SUMMARY.md` - Test data management overview
- `.kiro/TEST-DATA-QUICK-START.md` - Test data quick start
- `PlaywrightTestFramework.Core` - Core framework functionality
