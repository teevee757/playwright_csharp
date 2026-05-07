// ITestDataSeeder.cs - Interface for test data seeding operations

namespace PlaywrightTestFramework.Data.Seeding;

/// <summary>
/// Interface for seeding test data into databases.
/// </summary>
public interface ITestDataSeeder
{
    /// <summary>
    /// Seeds the database with default test data.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task SeedAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Seeds the database with a specific number of users.
    /// </summary>
    /// <param name="count">Number of users to seed.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task SeedUsersAsync(int count, CancellationToken cancellationToken = default);

    /// <summary>
    /// Seeds the database with a specific number of products.
    /// </summary>
    /// <param name="count">Number of products to seed.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task SeedProductsAsync(int count, CancellationToken cancellationToken = default);

    /// <summary>
    /// Seeds the database with custom data using a configuration action.
    /// </summary>
    /// <param name="configure">Configuration action for custom seeding.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task SeedCustomAsync(Func<TestDataFactory, Task> configure, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the seeded data for verification or further use.
    /// </summary>
    SeededData GetSeededData();
}

/// <summary>
/// Container for seeded test data.
/// </summary>
public record SeededData
{
    /// <summary>
    /// Gets the seeded users.
    /// </summary>
    public List<Models.TestUser> Users { get; init; } = [];

    /// <summary>
    /// Gets the seeded products.
    /// </summary>
    public List<Models.TestProduct> Products { get; init; } = [];

    /// <summary>
    /// Gets the timestamp when data was seeded.
    /// </summary>
    public DateTime SeededAt { get; init; } = DateTime.UtcNow;

    /// <summary>
    /// Gets custom seeded data by key.
    /// </summary>
    public Dictionary<string, object> CustomData { get; init; } = [];
}
