// InMemoryTestDatabase.cs - In-memory test database (EF Core InMemory provider)

using PlaywrightTestFramework.Data.Configuration;

namespace PlaywrightTestFramework.Data.Database;

/// <summary>
/// In-memory test database implementation using EF Core InMemory provider.
/// Fast and lightweight, ideal for unit tests.
/// </summary>
public class InMemoryTestDatabase : BaseTestDatabase
{
    private readonly Dictionary<string, object> _data = [];
    private readonly string _connectionString;

    /// <summary>
    /// Initializes a new instance of the <see cref="InMemoryTestDatabase"/> class.
    /// </summary>
    public InMemoryTestDatabase(DatabaseOptions options, ILogger logger)
        : base(options, logger)
    {
        _connectionString = $"InMemory:{options.DatabaseName}";
        IsReady = true;
    }

    /// <inheritdoc/>
    public override string ConnectionString => _connectionString;

    /// <inheritdoc/>
    public override Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        Logger.LogInformation("Initializing in-memory database");

        if (Options.AutoSeed)
        {
            return SeedAsync(cancellationToken);
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public override Task SeedAsync(CancellationToken cancellationToken = default)
    {
        Logger.LogInformation("Seeding in-memory database");
        // In-memory seeding is typically done through EF Core DbContext
        // This is a placeholder for custom seeding logic
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public override Task ClearAsync(CancellationToken cancellationToken = default)
    {
        Logger.LogInformation("Clearing in-memory database");
        _data.Clear();
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public override Task<int> ExecuteSqlAsync(string sql, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sql);

        if (Options.LogSqlCommands)
        {
            Logger.LogDebug("Executing SQL: {Sql}", sql);
        }

        // In-memory provider doesn't support raw SQL execution
        Logger.LogWarning("Raw SQL execution not supported for in-memory database");
        return Task.FromResult(0);
    }

    /// <summary>
    /// Stores data in the in-memory collection.
    /// </summary>
    public void Store<T>(string key, T value) where T : notnull
    {
        _data[key] = value;
        Logger.LogDebug("Stored data with key: {Key}", key);
    }

    /// <summary>
    /// Retrieves data from the in-memory collection.
    /// </summary>
    public T? Get<T>(string key) where T : class
    {
        if (_data.TryGetValue(key, out var value) && value is T typedValue)
        {
            return typedValue;
        }

        return null;
    }

    /// <summary>
    /// Checks if a key exists in the in-memory collection.
    /// </summary>
    public bool Contains(string key) => _data.ContainsKey(key);

    /// <summary>
    /// Removes data from the in-memory collection.
    /// </summary>
    public bool Remove(string key) => _data.Remove(key);
}
