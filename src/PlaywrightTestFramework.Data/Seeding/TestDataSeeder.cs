// TestDataSeeder.cs - Service for seeding test data into databases

using PlaywrightTestFramework.Data.Configuration;
using PlaywrightTestFramework.Data.Database;
using PlaywrightTestFramework.Data.Models;

namespace PlaywrightTestFramework.Data.Seeding;

/// <summary>
/// Service for seeding test data into databases using TestDataFactory.
/// </summary>
public class TestDataSeeder : ITestDataSeeder
{
    private readonly TestDataFactory _dataFactory;
    private readonly ITestDatabase _database;
    private readonly DataOptions _options;
    private readonly ILogger<TestDataSeeder> _logger;
    private readonly SeededData _seededData = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="TestDataSeeder"/> class.
    /// </summary>
    public TestDataSeeder(
        TestDataFactory dataFactory,
        ITestDatabase database,
        DataOptions options,
        ILogger<TestDataSeeder> logger)
    {
        _dataFactory = dataFactory;
        _database = database;
        _options = options;
        _logger = logger;
    }

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting default test data seeding");

        await SeedUsersAsync(DataConstants.SeedData.DefaultUserCount, cancellationToken).ConfigureAwait(false);
        await SeedProductsAsync(DataConstants.SeedData.DefaultProductCount, cancellationToken).ConfigureAwait(false);

        _logger.LogInformation("Default test data seeding completed");
    }

    /// <inheritdoc/>
    public async Task SeedUsersAsync(int count, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

        _logger.LogInformation("Seeding {Count} test users", count);

        var users = _dataFactory.CreateUsers(count).ToList();
        
        // Insert users into database
        foreach (var user in users)
        {
            await InsertUserAsync(user, cancellationToken).ConfigureAwait(false);
        }

        _seededData.Users.AddRange(users);
        _logger.LogInformation("Seeded {Count} test users", users.Count);
    }

    /// <inheritdoc/>
    public async Task SeedProductsAsync(int count, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

        _logger.LogInformation("Seeding {Count} test products", count);

        var products = _dataFactory.CreateProducts(count).ToList();
        
        // Insert products into database
        foreach (var product in products)
        {
            await InsertProductAsync(product, cancellationToken).ConfigureAwait(false);
        }

        _seededData.Products.AddRange(products);
        _logger.LogInformation("Seeded {Count} test products", products.Count);
    }

    /// <inheritdoc/>
    public async Task SeedCustomAsync(Func<TestDataFactory, Task> configure, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(configure);

        _logger.LogInformation("Seeding custom test data");

        await configure(_dataFactory).ConfigureAwait(false);

        _logger.LogInformation("Custom test data seeding completed");
    }

    /// <inheritdoc/>
    public SeededData GetSeededData() => _seededData;

    /// <summary>
    /// Inserts a user into the database.
    /// </summary>
    private async Task InsertUserAsync(TestUser user, CancellationToken cancellationToken)
    {
        var sql = $@"
            INSERT INTO Users (Id, Username, Email, Password, FirstName, LastName, PhoneNumber, DateOfBirth, Role, IsActive, CreatedAt)
            VALUES (
                '{user.Id}',
                '{user.Username}',
                '{user.Email}',
                '{user.Password}',
                '{user.FirstName}',
                '{user.LastName}',
                {(user.PhoneNumber != null ? $"'{user.PhoneNumber}'" : "NULL")},
                {(user.DateOfBirth.HasValue ? $"'{user.DateOfBirth.Value:yyyy-MM-dd}'" : "NULL")},
                '{user.Role}',
                {(user.IsActive ? "1" : "0")},
                '{user.CreatedAt:yyyy-MM-dd HH:mm:ss}'
            );";

        try
        {
            await _database.ExecuteSqlAsync(sql, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to insert user {UserId} via SQL, table may not exist", user.Id);
        }
    }

    /// <summary>
    /// Inserts a product into the database.
    /// </summary>
    private async Task InsertProductAsync(TestProduct product, CancellationToken cancellationToken)
    {
        var sql = $@"
            INSERT INTO Products (Id, Name, Description, Sku, Price, Category, StockQuantity, IsActive, ImageUrl, CreatedAt)
            VALUES (
                '{product.Id}',
                '{product.Name.Replace("'", "''")}',
                '{product.Description.Replace("'", "''")}',
                '{product.Sku}',
                {product.Price},
                '{product.Category}',
                {product.StockQuantity},
                {(product.IsActive ? "1" : "0")},
                {(product.ImageUrl != null ? $"'{product.ImageUrl}'" : "NULL")},
                '{product.CreatedAt:yyyy-MM-dd HH:mm:ss}'
            );";

        try
        {
            await _database.ExecuteSqlAsync(sql, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to insert product {ProductId} via SQL, table may not exist", product.Id);
        }
    }
}
