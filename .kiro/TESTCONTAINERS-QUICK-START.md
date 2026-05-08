# Testcontainers & Database Seeding - Quick Start Guide

## Overview

The framework now supports **real database testing** with automatic provisioning using Testcontainers. No manual database setup required!

### Supported Databases

✅ **SQL Server** - Microsoft SQL Server 2022 (Testcontainers)
✅ **PostgreSQL** - PostgreSQL 16 (Testcontainers)
✅ **MySQL** - MySQL 8.0 (Testcontainers)
✅ **SQLite** - File-based, no container needed
✅ **InMemory** - EF Core InMemory provider (fastest)

### Key Features

- 🐳 **Automatic provisioning** - Containers start/stop automatically
- 🌱 **Database seeding** - Load test data from SQL scripts or builders
- 🧹 **Automatic cleanup** - Data cleared after tests
- 📸 **Snapshots** - Fast database reset for test isolation
- 🔄 **Reset capability** - Return to known state between tests
- ⚡ **Fast** - InMemory for unit tests, containers for integration

## 5-Minute Quick Start

### 1. Configure Database

```json
// appsettings.json
{
  "Database": {
    "Provider": "SqlServer",
    "DatabaseName": "TestDatabase",
    "Username": "testuser",
    "Password": "Test@1234!",
    "UseTestcontainers": true,
    "AutoSeed": true,
    "AutoClear": true,
    "EnableSnapshots": false,
    "SeedScriptsPath": "test-data/sql",
    "CommandTimeoutSeconds": 30,
    "LogSqlCommands": false
  }
}
```

### 2. Create Test Database

```csharp
using PlaywrightTestFramework.Data.Database;
using PlaywrightTestFramework.Data.Configuration;

// Configure options
var options = new DatabaseOptions
{
    Provider = "SqlServer",  // or PostgreSQL, MySQL, SQLite, InMemory
    UseTestcontainers = true,
    AutoSeed = true,
    AutoClear = true
};

// Create factory
var factory = new TestDatabaseFactory(options, logger);

// Create database (starts container automatically)
await using var database = await factory.CreateAsync();

// Initialize schema
await database.InitializeAsync();

// Database is ready to use!
var connectionString = database.ConnectionString;
```

### 3. Use in Tests

```csharp
[TestFixture]
public class DatabaseTests
{
    private ITestDatabase _database = null!;

    [OneTimeSetUp]
    public async Task OneTimeSetup()
    {
        var options = new DatabaseOptions { Provider = "SqlServer" };
        var factory = new TestDatabaseFactory(options, logger);
        _database = await factory.CreateAsync();
        await _database.InitializeAsync();
    }

    [SetUp]
    public async Task Setup()
    {
        // Reset database before each test
        await _database.ResetAsync();
    }

    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        await _database.DisposeAsync();
    }

    [Test]
    public async Task TestWithRealDatabase()
    {
        // Database is seeded and ready
        var sql = "SELECT COUNT(*) FROM Users";
        var count = await _database.ExecuteSqlAsync(sql);
        
        Assert.That(count, Is.GreaterThan(0));
    }
}
```

## Database Providers

### SQL Server (Testcontainers)

```csharp
var options = new DatabaseOptions
{
    Provider = "SqlServer",
    UseTestcontainers = true,
    DatabaseName = "TestDb"
};

var factory = new TestDatabaseFactory(options, logger);
await using var db = await factory.CreateAsync();

// Container: mcr.microsoft.com/mssql/server:2022-latest
// Port: 1433 (mapped to random host port)
// Cleanup: Automatic on disposal
```

**Best for**: Windows-centric applications, complex stored procedures, SQL Server-specific features

### PostgreSQL (Testcontainers)

```csharp
var options = new DatabaseOptions
{
    Provider = "PostgreSQL",
    UseTestcontainers = true,
    DatabaseName = "testdb",
    Username = "postgres",
    Password = "postgres"
};

var factory = new TestDatabaseFactory(options, logger);
await using var db = await factory.CreateAsync();

// Container: postgres:16-alpine
// Port: 5432 (mapped to random host port)
// Cleanup: Automatic on disposal
```

**Best for**: Open-source projects, JSON data, advanced SQL features, high concurrency

### MySQL (Testcontainers)

```csharp
var options = new DatabaseOptions
{
    Provider = "MySQL",
    UseTestcontainers = true,
    DatabaseName = "testdb",
    Username = "root",
    Password = "mysql"
};

var factory = new TestDatabaseFactory(options, logger);
await using var db = await factory.CreateAsync();

// Container: mysql:8.0
// Port: 3306 (mapped to random host port)
// Cleanup: Automatic on disposal
```

**Best for**: Web applications, read-heavy workloads, replication scenarios

### SQLite (File-based)

```csharp
var options = new DatabaseOptions
{
    Provider = "SQLite",
    DatabaseName = "test.db"
};

var factory = new TestDatabaseFactory(options, logger);
await using var db = await factory.CreateAsync();

// No container needed
// File: test.db in current directory
// Cleanup: File deleted on disposal
```

**Best for**: Lightweight tests, CI/CD pipelines, no Docker required

### InMemory (Fastest)

```csharp
var options = new DatabaseOptions
{
    Provider = "InMemory",
    DatabaseName = "TestDb"
};

var factory = new TestDatabaseFactory(options, logger);
await using var db = await factory.CreateAsync();

// No container, no file
// Pure in-memory (EF Core InMemory provider)
// Cleanup: Automatic
```

**Best for**: Unit tests, fast feedback, no persistence needed

## Database Seeding

### Method 1: SQL Scripts

```
test-data/
├── sql/
│   ├── 01-schema.sql
│   ├── 02-seed-users.sql
│   └── 03-seed-products.sql
```

```csharp
var options = new DatabaseOptions
{
    Provider = "SqlServer",
    SeedScriptsPath = "test-data/sql",
    AutoSeed = true
};

await using var db = await factory.CreateAsync();
await db.InitializeAsync();  // Executes scripts in order
```

**SQL Script Example** (`02-seed-users.sql`):
```sql
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY,
    Username NVARCHAR(100) NOT NULL,
    Email NVARCHAR(255) NOT NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE()
);

INSERT INTO Users (Username, Email) VALUES
('testuser1', 'test1@example.com'),
('testuser2', 'test2@example.com'),
('admin', 'admin@example.com');
```

### Method 2: Test Data Builders

```csharp
using PlaywrightTestFramework.Data;
using PlaywrightTestFramework.Data.Builders;

// Create test data
var dataFactory = new TestDataFactory(dataOptions, cleanup, logger);
var users = dataFactory.CreateUsers(10);

// Insert into database
await using var db = await dbFactory.CreateAsync();
await db.InitializeAsync();

foreach (var user in users)
{
    var sql = $@"
        INSERT INTO Users (Username, Email, Password)
        VALUES ('{user.Username}', '{user.Email}', '{user.Password}')";
    await db.ExecuteSqlAsync(sql);
}
```

### Method 3: Entity Framework Core

```csharp
public class TestDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Product> Products { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(_database.ConnectionString);
    }
}

// Seed with EF Core
await using var context = new TestDbContext();
await context.Database.EnsureCreatedAsync();

var users = dataFactory.CreateUsers(10);
context.Users.AddRange(users);
await context.SaveChangesAsync();
```

### Method 4: Custom Seed Logic

```csharp
public class CustomTestDatabase : SqlServerTestDatabase
{
    public override async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        // Custom seeding logic
        await ExecuteSqlAsync("CREATE TABLE CustomTable (Id INT, Name NVARCHAR(100))");
        
        for (int i = 0; i < 100; i++)
        {
            await ExecuteSqlAsync($"INSERT INTO CustomTable VALUES ({i}, 'Item{i}')");
        }
        
        Logger.LogInformation("Custom seed completed");
    }
}
```

## Database Operations

### Reset Database

```csharp
// Clear all data and re-seed
await database.ResetAsync();

// Now database is back to initial seeded state
```

### Clear Database

```csharp
// Remove all data but keep schema
await database.ClearAsync();
```

### Execute SQL

```csharp
// Single command
var rowsAffected = await database.ExecuteSqlAsync(
    "UPDATE Users SET IsActive = 1 WHERE Role = 'Admin'"
);

// Multiple commands
await database.ExecuteSqlAsync(@"
    DELETE FROM Orders WHERE Status = 'Cancelled';
    DELETE FROM OrderItems WHERE OrderId NOT IN (SELECT Id FROM Orders);
");
```

### Snapshots (Fast Reset)

```csharp
var options = new DatabaseOptions
{
    Provider = "SqlServer",
    EnableSnapshots = true
};

await using var db = await factory.CreateAsync();
await db.InitializeAsync();

// Create snapshot after seeding
await db.CreateSnapshotAsync("initial-state");

// Run tests that modify data...
await db.ExecuteSqlAsync("DELETE FROM Users");

// Restore to snapshot (much faster than clear + seed)
await db.RestoreSnapshotAsync("initial-state");
```

## Common Patterns

### Pattern 1: Shared Database Per Test Class

```csharp
[TestFixture]
public class UserTests
{
    private static ITestDatabase _database = null!;

    [OneTimeSetUp]
    public static async Task OneTimeSetup()
    {
        var options = new DatabaseOptions { Provider = "SqlServer" };
        var factory = new TestDatabaseFactory(options, logger);
        _database = await factory.CreateAsync();
        await _database.InitializeAsync();
    }

    [SetUp]
    public async Task Setup()
    {
        await _database.ResetAsync();  // Clean state per test
    }

    [OneTimeTearDown]
    public static async Task OneTimeTearDown()
    {
        await _database.DisposeAsync();
    }
}
```

### Pattern 2: Database Per Test

```csharp
[TestFixture]
public class IsolatedTests
{
    [Test]
    public async Task TestWithOwnDatabase()
    {
        var options = new DatabaseOptions { Provider = "InMemory" };
        var factory = new TestDatabaseFactory(options, logger);
        
        await using var db = await factory.CreateAsync();
        await db.InitializeAsync();
        
        // Test has its own isolated database
        await db.ExecuteSqlAsync("INSERT INTO Users VALUES (...)");
        
        // Automatic cleanup on disposal
    }
}
```

### Pattern 3: Snapshot-Based Reset

```csharp
[TestFixture]
public class FastResetTests
{
    private static ITestDatabase _database = null!;

    [OneTimeSetUp]
    public static async Task OneTimeSetup()
    {
        var options = new DatabaseOptions
        {
            Provider = "SqlServer",
            EnableSnapshots = true
        };
        
        var factory = new TestDatabaseFactory(options, logger);
        _database = await factory.CreateAsync();
        await _database.InitializeAsync();
        
        // Create snapshot once
        await _database.CreateSnapshotAsync("clean");
    }

    [SetUp]
    public async Task Setup()
    {
        // Fast restore from snapshot
        await _database.RestoreSnapshotAsync("clean");
    }
}
```

### Pattern 4: BDD with Database

```csharp
[Binding]
public class DatabaseSteps : IAsyncDisposable
{
    private readonly ITestDatabase _database;

    public DatabaseSteps()
    {
        var options = new DatabaseOptions { Provider = "PostgreSQL" };
        var factory = new TestDatabaseFactory(options, logger);
        _database = factory.CreateAsync().GetAwaiter().GetResult();
        _database.InitializeAsync().GetAwaiter().GetResult();
    }

    [Given(@"the database is empty")]
    public async Task GivenTheDatabaseIsEmpty()
    {
        await _database.ClearAsync();
    }

    [Given(@"the database contains test data")]
    public async Task GivenTheDatabaseContainsTestData()
    {
        await _database.SeedAsync();
    }

    public async ValueTask DisposeAsync()
    {
        await _database.DisposeAsync();
    }
}
```

## Configuration Examples

### Development (Fast)

```json
{
  "Database": {
    "Provider": "InMemory",
    "AutoSeed": true,
    "AutoClear": true
  }
}
```

### CI/CD (SQLite)

```json
{
  "Database": {
    "Provider": "SQLite",
    "DatabaseName": "test.db",
    "AutoSeed": true,
    "AutoClear": true
  }
}
```

### Integration Tests (Testcontainers)

```json
{
  "Database": {
    "Provider": "SqlServer",
    "UseTestcontainers": true,
    "AutoSeed": true,
    "AutoClear": true,
    "EnableSnapshots": true,
    "SeedScriptsPath": "test-data/sql"
  }
}
```

### Production-Like (PostgreSQL)

```json
{
  "Database": {
    "Provider": "PostgreSQL",
    "UseTestcontainers": true,
    "DatabaseName": "integration_tests",
    "Username": "testuser",
    "Password": "Test@1234!",
    "AutoSeed": true,
    "EnableSnapshots": false,
    "CommandTimeoutSeconds": 60
  }
}
```

## Best Practices

### ✅ DO

1. **Use InMemory for unit tests** - Fastest feedback
2. **Use Testcontainers for integration tests** - Real database behavior
3. **Reset database between tests** - Ensure test isolation
4. **Use snapshots for large seed data** - Faster than clear + seed
5. **Dispose databases properly** - Use `await using`
6. **Version your seed scripts** - Track schema changes
7. **Use test data builders** - Generate realistic data

### ❌ DON'T

1. **Don't share database state between tests** - Causes flaky tests
2. **Don't forget to dispose** - Containers keep running
3. **Don't use production databases** - Use isolated test databases
4. **Don't hardcode connection strings** - Use configuration
5. **Don't skip cleanup** - Leaves containers running
6. **Don't use Testcontainers for every test** - Too slow for unit tests

## Troubleshooting

### Issue: "Docker not found"

**Cause**: Docker Desktop not installed or not running.

**Solution**:
```bash
# Install Docker Desktop
# Start Docker Desktop
# Verify: docker ps
```

### Issue: "Container startup timeout"

**Cause**: Slow container pull or insufficient resources.

**Solution**:
```csharp
var options = new DatabaseOptions
{
    Provider = "SqlServer",
    CommandTimeoutSeconds = 120  // Increase timeout
};
```

### Issue: "Port already in use"

**Cause**: Previous container not cleaned up.

**Solution**:
```bash
# List containers
docker ps -a

# Remove all test containers
docker rm -f $(docker ps -aq --filter "name=playwright")
```

### Issue: "Tests are slow"

**Cause**: Using Testcontainers for every test.

**Solution**:
- Use InMemory for unit tests
- Share database per test class, not per test
- Use snapshots for fast reset

## Performance Comparison

| Provider | Startup | Reset | Best For |
|----------|---------|-------|----------|
| InMemory | <1ms | <1ms | Unit tests |
| SQLite | <10ms | <10ms | Fast integration tests |
| SQL Server (Container) | ~10s | ~100ms | Integration tests |
| PostgreSQL (Container) | ~5s | ~100ms | Integration tests |
| MySQL (Container) | ~15s | ~100ms | Integration tests |

## Next Steps

1. **Choose provider** - InMemory for speed, Testcontainers for realism
2. **Create seed scripts** - SQL files in `test-data/sql/`
3. **Configure options** - Update `appsettings.json`
4. **Write tests** - Use database in integration tests
5. **Optimize** - Use snapshots for large datasets

## See Also

- `src/PlaywrightTestFramework.Data/Database/` - Database implementations
- `.kiro/TEST-DATA-QUICK-START.md` - Test data generation
- `docker-compose.yml` - Demo application containers
- `.kiro/PLAYWRIGHT-PAIN-POINTS.md` - Test data pain points (Section 7)
