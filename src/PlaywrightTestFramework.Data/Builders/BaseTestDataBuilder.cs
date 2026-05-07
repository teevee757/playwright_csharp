// BaseTestDataBuilder.cs - Base class for test data builders using Bogus

using PlaywrightTestFramework.Data.Configuration;

namespace PlaywrightTestFramework.Data.Builders;

/// <summary>
/// Base class for test data builders that use Bogus for data generation.
/// Provides common functionality for all builders.
/// </summary>
/// <typeparam name="T">The type of object to build.</typeparam>
public abstract class BaseTestDataBuilder<T> : ITestDataBuilder<T> where T : class
{
    private readonly DataOptions _options;
    private readonly ILogger? _logger;
    protected Faker<T> Faker { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="BaseTestDataBuilder{T}"/> class.
    /// </summary>
    /// <param name="options">Data generation options.</param>
    /// <param name="logger">Optional logger instance.</param>
    protected BaseTestDataBuilder(DataOptions options, ILogger? logger = null)
    {
        _options = options;
        _logger = logger;
        Faker = CreateFaker();
    }

    /// <summary>
    /// Creates and configures the Faker instance.
    /// Override this method to customize data generation rules.
    /// </summary>
    /// <returns>A configured Faker instance.</returns>
    protected abstract Faker<T> CreateFaker();

    /// <summary>
    /// Builds a single instance of the object.
    /// </summary>
    /// <returns>A new instance of type T.</returns>
    public virtual T Build()
    {
        _logger?.LogDebug("Building single instance of {Type}", typeof(T).Name);
        var instance = Faker.Generate();
        OnAfterBuild(instance);
        return instance;
    }

    /// <summary>
    /// Builds multiple instances of the object.
    /// </summary>
    /// <param name="count">The number of instances to build.</param>
    /// <returns>A collection of instances of type T.</returns>
    public virtual IEnumerable<T> Build(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

        _logger?.LogDebug("Building {Count} instances of {Type}", count, typeof(T).Name);
        var instances = Faker.Generate(count);
        
        foreach (var instance in instances)
        {
            OnAfterBuild(instance);
        }

        return instances;
    }

    /// <summary>
    /// Resets the builder to its default state.
    /// </summary>
    /// <returns>The builder instance for method chaining.</returns>
    public virtual ITestDataBuilder<T> Reset()
    {
        _logger?.LogDebug("Resetting builder for {Type}", typeof(T).Name);
        Faker = CreateFaker();
        return this;
    }

    /// <summary>
    /// Hook method called after each instance is built.
    /// Override to perform post-build operations like tracking or logging.
    /// </summary>
    /// <param name="instance">The built instance.</param>
    protected virtual void OnAfterBuild(T instance)
    {
        // Default implementation does nothing
        // Override in derived classes to add tracking, logging, etc.
    }

    /// <summary>
    /// Gets the configured locale for data generation.
    /// </summary>
    protected string Locale => _options.Locale;

    /// <summary>
    /// Gets the configured seed for reproducible data generation.
    /// </summary>
    protected int? Seed => _options.Seed;

    /// <summary>
    /// Gets whether unique identifiers should be used.
    /// </summary>
    protected bool UseUniqueIdentifiers => _options.UseUniqueIdentifiers;

    /// <summary>
    /// Generates a unique identifier string.
    /// </summary>
    /// <param name="prefix">Optional prefix for the identifier.</param>
    /// <returns>A unique identifier string.</returns>
    protected string GenerateUniqueId(string prefix = "")
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var guid = Guid.NewGuid().ToString("N")[..8];
        return $"{prefix}{timestamp}-{guid}";
    }
}
