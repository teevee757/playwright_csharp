// DatabaseSeedingExample.cs - Example usage of database seeding with Testcontainers

using PlaywrightTestFramework.Data.Configuration;
using PlaywrightTestFramework.Data.Database;
using PlaywrightTestFramework.Data.Seeding;
using PlaywrightTestFramework.Data.Cleanup;

namespace PlaywrightTestFramework.Data.Examples;

/// <summary>
/// Example demonstrating how to use Testcontainers and data seeding in tests.
/// </summary>
public class DatabaseSeedingExample
{
    /// <summary>
    /// Example: Basic database setup with seeding.
    /// </summary>
    public static async Task BasicDatabaseSetupAsync()
    {
        // Configure database options
        var dbOptions = new DatabaseOptions
        {
            Provider = DataConstants.Database.SqlServer,
            DatabaseName = "TestDb",
            Username = DataConstants.Database.DefaultUsername,
            Password = DataConstants.Database.DefaultPassword,
            AutoSeed = true,
            SeedScriptsPath = "SeedScripts"
        };

        // Configure data generation options
        var dataOptions = new DataOptions
        {
            Locale = "en_US",
            Seed = 12345, // For reproducible data
            UseUniqueIdentifiers = true,
            TrackGeneratedData = true
        };

        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        var dbLogger = loggerFactory.CreateLogger<TestDatabaseFactory>();
        var cleanupLogger = loggerFactory.CreateLogger<TestDataCleanup>();
        var factoryLogger = loggerFactory.CreateLogger<TestDataFactory>();

        // Create database with Testcontainers
        var dbFactory = new TestDatabaseFactory(dbOptions, dbLogger);
        await using var database = await dbFactory.CreateAsync();

        // Initialize database schema
        await database.InitializeAsync();

        // Create test data factory
        var cleanup = new TestDataCleanup(dataOptions, cleanupLogger);
        await using var dataFactory = new TestDataFactory(dataOptions, cleanup, factoryLogger);

        // Create seeder
        var seederFactory = new TestDataSeederFactory(
            dataFactory,
            dataOptions,
            loggerFactory.CreateLogger<TestDataSeederFactory>());

        var seeder = seederFactory.CreateSeeder(database, dbOptions);

        // Seed database with test data
        await seeder.SeedAsync();

        // Get seeded data for verification
        var seededData = seeder.GetSeededData();
        Console.WriteLine($"Seeded {seededData.Users.Count} users");
        Console.WriteLine($"Seeded {seededData.Products.Count} products");

        // Use the database in tests...
        // Connection string: database.ConnectionString
    }

    /// <summary>
    /// Example: Custom seeding with specific data.
    /// </summary>
    public static async Task CustomSeedingAsync()
    {
        var dbOptions = new DatabaseOptions { Provider = "InMemory" };
        var dataOptions = new DataOptions();

        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        var dbLogger = loggerFactory.CreateLogger<TestDatabaseFactory>();
        var cleanupLogger = loggerFactory.CreateLogger<TestDataCleanup>();
        var factoryLogger = loggerFactory.CreateLogger<TestDataFactory>();

        var dbFactory = new TestDatabaseFactory(dbOptions, dbLogger);
        await using var database = await dbFactory.CreateAsync();
        await database.InitializeAsync();

        var cleanup = new TestDataCleanup(dataOptions, cleanupLogger);
        await using var dataFactory = new TestDataFactory(dataOptions, cleanup, factoryLogger);

        var seederFactory = new TestDataSeederFactory(
            dataFactory,
            dataOptions,
            loggerFactory.CreateLogger<TestDataSeederFactory>());

        var seeder = seederFactory.CreateEfCoreSeeder(database);

        // Seed specific data
        await seeder.SeedUsersAsync(5);
        await seeder.SeedProductsAsync(20);

        // Custom seeding with configuration
        await seeder.SeedCustomAsync(async factory =>
        {
            // Create admin users
            var admins = factory.CreateUsers(3, builder => builder.AsAdmin());
            
            // Create premium products
            var premiumProducts = factory.CreateProducts(10, builder =>
                builder.WithCategory("Premium").WithPriceRange(100m, 1000m));

            Console.WriteLine($"Created {admins.Count()} admin users");
            Console.WriteLine($"Created {premiumProducts.Count()} premium products");
        });
    }

    /// <summary>
    /// Example: Database snapshots for fast test isolation.
    /// </summary>
    public static async Task DatabaseSnapshotsAsync()
    {
        var dbOptions = new DatabaseOptions
        {
            Provider = DataConstants.Database.SqlServer,
            EnableSnapshots = true
        };

        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        var dbLogger = loggerFactory.CreateLogger<TestDatabaseFactory>();

        var dbFactory = new TestDatabaseFactory(dbOptions, dbLogger);
        await using var database = await dbFactory.CreateAsync();
        await database.InitializeAsync();

        // Seed initial data
        await database.SeedAsync();

        // Create snapshot of clean state
        await database.CreateSnapshotAsync("clean-state");

        // Run tests that modify data...
        // Modify database state here

        // Restore to clean state (faster than re-seeding)
        await database.RestoreSnapshotAsync("clean-state");

        // Database is now back to clean state
    }

    /// <summary>
    /// Example: Using test data builders directly.
    /// </summary>
    public static async Task DirectBuilderUsageAsync()
    {
        var dataOptions = new DataOptions
        {
            Seed = null, // Random data each time
            UseUniqueIdentifiers = true
        };

        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        var cleanupLogger = loggerFactory.CreateLogger<TestDataCleanup>();
        var factoryLogger = loggerFactory.CreateLogger<TestDataFactory>();

        var cleanup = new TestDataCleanup(dataOptions, cleanupLogger);
        await using var factory = new TestDataFactory(dataOptions, cleanup, factoryLogger);

        // Create single user
        var user = factory.CreateUser(builder => builder
            .AsAdmin()
            .WithEmailDomain("testcompany.com"));

        Console.WriteLine($"Created user: {user.Username} ({user.Email})");

        // Create multiple products
        var products = factory.CreateProducts(5, builder => builder
            .WithCategory("Electronics")
            .WithPriceRange(50m, 500m)
            .InStock());

        Console.WriteLine($"Created {products.Count()} products");

        // Cleanup is automatic on dispose
    }

    /// <summary>
    /// Example: Multiple database providers.
    /// </summary>
    public static async Task MultipleProvidersAsync()
    {
        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());

        // SQL Server
        var sqlServerOptions = new DatabaseOptions { Provider = "SqlServer" };
        var sqlServerFactory = new TestDatabaseFactory(
            sqlServerOptions,
            loggerFactory.CreateLogger<TestDatabaseFactory>());
        await using var sqlServerDb = await sqlServerFactory.CreateAsync();

        // PostgreSQL
        var postgresOptions = new DatabaseOptions { Provider = "PostgreSQL" };
        var postgresFactory = new TestDatabaseFactory(
            postgresOptions,
            loggerFactory.CreateLogger<TestDatabaseFactory>());
        await using var postgresDb = await postgresFactory.CreateAsync();

        // In-Memory (fastest for unit tests)
        var inMemoryOptions = new DatabaseOptions { Provider = "InMemory" };
        var inMemoryFactory = new TestDatabaseFactory(
            inMemoryOptions,
            loggerFactory.CreateLogger<TestDatabaseFactory>());
        await using var inMemoryDb = await inMemoryFactory.CreateAsync();

        Console.WriteLine($"SQL Server: {sqlServerDb.ConnectionString}");
        Console.WriteLine($"PostgreSQL: {postgresDb.ConnectionString}");
        Console.WriteLine($"In-Memory: {inMemoryDb.ConnectionString}");
    }
}
