// TestDataSeederFactory.cs - Factory for creating test data seeders

using Microsoft.EntityFrameworkCore;
using PlaywrightTestFramework.Data.Configuration;
using PlaywrightTestFramework.Data.Database;

namespace PlaywrightTestFramework.Data.Seeding;

/// <summary>
/// Factory for creating test data seeders with appropriate configuration.
/// Supports both EF Core (LINQ) and raw SQL seeding strategies.
/// </summary>
public class TestDataSeederFactory
{
    private readonly TestDataFactory _dataFactory;
    private readonly DataOptions _dataOptions;
    private readonly ILogger<TestDataSeederFactory> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TestDataSeederFactory"/> class.
    /// </summary>
    public TestDataSeederFactory(
        TestDataFactory dataFactory,
        DataOptions dataOptions,
        ILogger<TestDataSeederFactory> logger)
    {
        _dataFactory = dataFactory;
        _dataOptions = dataOptions;
        _logger = logger;
    }

    /// <summary>
    /// Creates a seeder based on the configured <see cref="DatabaseOptions.SeedingStrategy"/>.
    /// Defaults to EF Core (LINQ) if not specified.
    /// </summary>
    public ITestDataSeeder CreateSeeder(ITestDatabase database, DatabaseOptions dbOptions)
    {
        _logger.LogInformation(
            "Creating seeder — Provider: {Provider}, Strategy: {Strategy}",
            dbOptions.Provider,
            dbOptions.SeedingStrategy);

        return dbOptions.SeedingStrategy.ToLowerInvariant() switch
        {
            "sql" => CreateSqlSeeder(database),
            "efcore" => CreateEfCoreSeeder(database),
            _ => CreateEfCoreSeeder(database)
        };
    }

    /// <summary>
    /// Creates a raw SQL-based seeder. Uses direct INSERT statements.
    /// Best for: existing SQL scripts, stored procedures, or when EF Core isn't suitable.
    /// </summary>
    public ITestDataSeeder CreateSqlSeeder(ITestDatabase database)
    {
        _logger.LogInformation("Creating SQL-based seeder");
        var logger = CreateLogger<TestDataSeeder>();
        return new TestDataSeeder(_dataFactory, database, _dataOptions, logger);
    }

    /// <summary>
    /// Creates an EF Core / LINQ-based seeder. Uses DbContext with AddRangeAsync and LINQ queries.
    /// Best for: type-safe seeding, querying seeded data, and staying in sync with C#.
    /// </summary>
    public EfCoreTestDataSeeder CreateEfCoreSeeder(ITestDatabase database)
    {
        _logger.LogInformation("Creating EF Core (LINQ) seeder");
        var dbContext = CreateDbContext(database);
        var logger = CreateLogger<EfCoreTestDataSeeder>();
        return new EfCoreTestDataSeeder(_dataFactory, dbContext, _dataOptions, logger);
    }

    /// <summary>
    /// Creates a DbContext configured for the specified database.
    /// </summary>
    private TestDbContext CreateDbContext(ITestDatabase database)
    {
        var optionsBuilder = new DbContextOptionsBuilder<TestDbContext>();

        if (database.ConnectionString.StartsWith("InMemory:", StringComparison.OrdinalIgnoreCase))
        {
            var dbName = database.ConnectionString.Replace("InMemory:", string.Empty);
            optionsBuilder.UseInMemoryDatabase(dbName);
        }
        else if (database.ConnectionString.Contains("Data Source=") && database.ConnectionString.Contains(".db"))
        {
            optionsBuilder.UseSqlite(database.ConnectionString);
        }
        else if (database.ConnectionString.Contains("Server=") || 
                 (database.ConnectionString.Contains("Data Source=") && !database.ConnectionString.Contains(".db")))
        {
            optionsBuilder.UseSqlServer(database.ConnectionString);
        }
        else if (database.ConnectionString.Contains("Host="))
        {
            optionsBuilder.UseNpgsql(database.ConnectionString);
        }
        else
        {
            optionsBuilder.UseInMemoryDatabase("TestDatabase");
        }

        return new TestDbContext(optionsBuilder.Options);
    }

    /// <summary>
    /// Creates a logger for a specific type.
    /// </summary>
    private ILogger<T> CreateLogger<T>()
    {
        var loggerFactory = LoggerFactory.Create(builder =>
        {
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Information);
        });

        return loggerFactory.CreateLogger<T>();
    }
}
