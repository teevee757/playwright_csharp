// TestDataFactory.cs - Factory for creating test data builders

using PlaywrightTestFramework.Data.Builders;
using PlaywrightTestFramework.Data.Cleanup;
using PlaywrightTestFramework.Data.Configuration;
using PlaywrightTestFramework.Data.Models;

namespace PlaywrightTestFramework.Data;

/// <summary>
/// Factory for creating test data builders with consistent configuration.
/// Provides a centralized entry point for test data generation.
/// </summary>
public class TestDataFactory : IAsyncDisposable
{
    private readonly DataOptions _options;
    private readonly ILogger<TestDataFactory> _logger;
    private readonly ITestDataCleanup _cleanup;
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="TestDataFactory"/> class.
    /// </summary>
    /// <param name="options">Data generation options.</param>
    /// <param name="cleanup">Test data cleanup manager.</param>
    /// <param name="logger">Logger instance.</param>
    public TestDataFactory(
        DataOptions options,
        ITestDataCleanup cleanup,
        ILogger<TestDataFactory> logger)
    {
        _options = options;
        _cleanup = cleanup;
        _logger = logger;
    }

    /// <summary>
    /// Creates a new test user builder.
    /// </summary>
    /// <returns>A configured test user builder.</returns>
    public TestUserBuilder Users()
    {
        var logger = CreateLogger<TestUserBuilder>();
        return new TestUserBuilder(_options, logger);
    }

    /// <summary>
    /// Creates a new test product builder.
    /// </summary>
    /// <returns>A configured test product builder.</returns>
    public TestProductBuilder Products()
    {
        var logger = CreateLogger<TestProductBuilder>();
        return new TestProductBuilder(_options, logger);
    }

    /// <summary>
    /// Builds a test user and tracks it for cleanup.
    /// </summary>
    /// <param name="configure">Optional configuration action.</param>
    /// <returns>A generated test user.</returns>
    public TestUser CreateUser(Action<TestUserBuilder>? configure = null)
    {
        var builder = Users();
        configure?.Invoke(builder);
        var user = builder.Build();

        if (_options.TrackGeneratedData)
        {
            _cleanup.Track(user.Id, nameof(TestUser));
        }

        return user;
    }

    /// <summary>
    /// Builds multiple test users and tracks them for cleanup.
    /// </summary>
    /// <param name="count">Number of users to create.</param>
    /// <param name="configure">Optional configuration action.</param>
    /// <returns>A collection of generated test users.</returns>
    public IEnumerable<TestUser> CreateUsers(int count, Action<TestUserBuilder>? configure = null)
    {
        var builder = Users();
        configure?.Invoke(builder);
        var users = builder.Build(count).ToList();

        if (_options.TrackGeneratedData)
        {
            _cleanup.TrackMany(users.Select(u => u.Id), nameof(TestUser));
        }

        return users;
    }

    /// <summary>
    /// Builds a test product and tracks it for cleanup.
    /// </summary>
    /// <param name="configure">Optional configuration action.</param>
    /// <returns>A generated test product.</returns>
    public TestProduct CreateProduct(Action<TestProductBuilder>? configure = null)
    {
        var builder = Products();
        configure?.Invoke(builder);
        var product = builder.Build();

        if (_options.TrackGeneratedData)
        {
            _cleanup.Track(product.Id, nameof(TestProduct));
        }

        return product;
    }

    /// <summary>
    /// Builds multiple test products and tracks them for cleanup.
    /// </summary>
    /// <param name="count">Number of products to create.</param>
    /// <param name="configure">Optional configuration action.</param>
    /// <returns>A collection of generated test products.</returns>
    public IEnumerable<TestProduct> CreateProducts(int count, Action<TestProductBuilder>? configure = null)
    {
        var builder = Products();
        configure?.Invoke(builder);
        var products = builder.Build(count).ToList();

        if (_options.TrackGeneratedData)
        {
            _cleanup.TrackMany(products.Select(p => p.Id), nameof(TestProduct));
        }

        return products;
    }

    /// <summary>
    /// Gets the cleanup manager for manual cleanup operations.
    /// </summary>
    public ITestDataCleanup Cleanup => _cleanup;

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

    /// <summary>
    /// Disposes the factory and performs cleanup.
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _logger.LogInformation("Disposing TestDataFactory");

        await _cleanup.DisposeAsync().ConfigureAwait(false);

        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
