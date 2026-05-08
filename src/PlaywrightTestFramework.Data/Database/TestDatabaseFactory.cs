// TestDatabaseFactory.cs - Factory for creating test databases with Testcontainers

using DotNet.Testcontainers.Builders;
using PlaywrightTestFramework.Data.Configuration;
using Testcontainers.MsSql;
using Testcontainers.PostgreSql;
using Testcontainers.MySql;

namespace PlaywrightTestFramework.Data.Database;

/// <summary>
/// Factory for creating test databases using Testcontainers.
/// Supports SQL Server, PostgreSQL, MySQL, and in-memory databases.
/// </summary>
public class TestDatabaseFactory
{
    private readonly DatabaseOptions _options;
    private readonly ILogger<TestDatabaseFactory> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TestDatabaseFactory"/> class.
    /// </summary>
    /// <param name="options">Database configuration options.</param>
    /// <param name="logger">Logger instance.</param>
    public TestDatabaseFactory(DatabaseOptions options, ILogger<TestDatabaseFactory> logger)
    {
        _options = options;
        _logger = logger;
    }

    /// <summary>
    /// Creates a test database based on the configured provider.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A configured test database instance.</returns>
    public async Task<ITestDatabase> CreateAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating test database: {Provider}", _options.Provider);

        return _options.Provider.ToLowerInvariant() switch
        {
            "sqlserver" => await CreateSqlServerAsync(cancellationToken).ConfigureAwait(false),
            "postgresql" => await CreatePostgreSqlAsync(cancellationToken).ConfigureAwait(false),
            "mysql" => await CreateMySqlAsync(cancellationToken).ConfigureAwait(false),
            "sqlite" => CreateSqlite(),
            "inmemory" => CreateInMemory(),
            _ => throw new ArgumentException($"Unsupported database provider: {_options.Provider}")
        };
    }

    /// <summary>
    /// Creates a SQL Server test database using Testcontainers.
    /// </summary>
    private async Task<ITestDatabase> CreateSqlServerAsync(CancellationToken cancellationToken)
    {
        var container = new MsSqlBuilder()
            .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
            .WithPassword(_options.Password)
            .WithCleanUp(true)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilPortIsAvailable(1433))
            .Build();

        await container.StartAsync(cancellationToken).ConfigureAwait(false);

        _logger.LogInformation("SQL Server container started: {ContainerId}", container.Id);

        return new SqlServerTestDatabase(container, _options, _logger);
    }

    /// <summary>
    /// Creates a PostgreSQL test database using Testcontainers.
    /// </summary>
    private async Task<ITestDatabase> CreatePostgreSqlAsync(CancellationToken cancellationToken)
    {
        var container = new PostgreSqlBuilder()
            .WithImage("postgres:16-alpine")
            .WithDatabase(_options.DatabaseName)
            .WithUsername(_options.Username)
            .WithPassword(_options.Password)
            .WithCleanUp(true)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilPortIsAvailable(5432))
            .Build();

        await container.StartAsync(cancellationToken).ConfigureAwait(false);

        _logger.LogInformation("PostgreSQL container started: {ContainerId}", container.Id);

        return new PostgreSqlTestDatabase(container, _options, _logger);
    }

    /// <summary>
    /// Creates a MySQL test database using Testcontainers.
    /// </summary>
    private async Task<ITestDatabase> CreateMySqlAsync(CancellationToken cancellationToken)
    {
        var container = new MySqlBuilder()
            .WithImage("mysql:8.0")
            .WithDatabase(_options.DatabaseName)
            .WithUsername(_options.Username)
            .WithPassword(_options.Password)
            .WithCleanUp(true)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilPortIsAvailable(3306))
            .Build();

        await container.StartAsync(cancellationToken).ConfigureAwait(false);

        _logger.LogInformation("MySQL container started: {ContainerId}", container.Id);

        return new MySqlTestDatabase(container, _options, _logger);
    }

    /// <summary>
    /// Creates a SQLite test database (file-based).
    /// </summary>
    private ITestDatabase CreateSqlite()
    {
        _logger.LogInformation("Creating SQLite test database");
        return new SqliteTestDatabase(_options, _logger);
    }

    /// <summary>
    /// Creates an in-memory test database (EF Core InMemory provider).
    /// </summary>
    private ITestDatabase CreateInMemory()
    {
        _logger.LogInformation("Creating in-memory test database");
        return new InMemoryTestDatabase(_options, _logger);
    }
}
