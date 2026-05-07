// EfCoreTestDataSeeder.cs - Entity Framework Core-based test data seeder

using Microsoft.EntityFrameworkCore;
using PlaywrightTestFramework.Data.Configuration;
using PlaywrightTestFramework.Data.Database;
using PlaywrightTestFramework.Data.Models;

namespace PlaywrightTestFramework.Data.Seeding;

/// <summary>
/// Entity Framework Core-based test data seeder with better database integration.
/// </summary>
public class EfCoreTestDataSeeder : ITestDataSeeder
{
    private readonly TestDataFactory _dataFactory;
    private readonly TestDbContext _dbContext;
    private readonly DataOptions _options;
    private readonly ILogger<EfCoreTestDataSeeder> _logger;
    private readonly SeededData _seededData = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="EfCoreTestDataSeeder"/> class.
    /// </summary>
    public EfCoreTestDataSeeder(
        TestDataFactory dataFactory,
        TestDbContext dbContext,
        DataOptions options,
        ILogger<EfCoreTestDataSeeder> logger)
    {
        _dataFactory = dataFactory;
        _dbContext = dbContext;
        _options = options;
        _logger = logger;
    }

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting default test data seeding with EF Core");

        // Ensure database is created
        await _dbContext.Database.EnsureCreatedAsync(cancellationToken).ConfigureAwait(false);

        await SeedUsersAsync(DataConstants.SeedData.DefaultUserCount, cancellationToken).ConfigureAwait(false);
        await SeedProductsAsync(DataConstants.SeedData.DefaultProductCount, cancellationToken).ConfigureAwait(false);

        _logger.LogInformation("Default test data seeding completed");
    }

    /// <inheritdoc/>
    public async Task SeedUsersAsync(int count, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

        _logger.LogInformation("Seeding {Count} test users with EF Core", count);

        var users = _dataFactory.CreateUsers(count).ToList();
        
        await _dbContext.Users.AddRangeAsync(users, cancellationToken).ConfigureAwait(false);
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        _seededData.Users.AddRange(users);
        _logger.LogInformation("Seeded {Count} test users", users.Count);
    }

    /// <inheritdoc/>
    public async Task SeedProductsAsync(int count, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

        _logger.LogInformation("Seeding {Count} test products with EF Core", count);

        var products = _dataFactory.CreateProducts(count).ToList();
        
        await _dbContext.Products.AddRangeAsync(products, cancellationToken).ConfigureAwait(false);
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        _seededData.Products.AddRange(products);
        _logger.LogInformation("Seeded {Count} test products", products.Count);
    }

    /// <inheritdoc/>
    public async Task SeedCustomAsync(Func<TestDataFactory, Task> configure, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(configure);

        _logger.LogInformation("Seeding custom test data with EF Core");

        await configure(_dataFactory).ConfigureAwait(false);
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        _logger.LogInformation("Custom test data seeding completed");
    }

    /// <inheritdoc/>
    public SeededData GetSeededData() => _seededData;

    /// <summary>
    /// Seeds users with specific roles.
    /// </summary>
    public async Task SeedUsersByRoleAsync(string role, int count, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(role);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

        _logger.LogInformation("Seeding {Count} users with role {Role}", count, role);

        var users = _dataFactory.CreateUsers(count, builder => builder.WithRole(role)).ToList();
        
        await _dbContext.Users.AddRangeAsync(users, cancellationToken).ConfigureAwait(false);
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        _seededData.Users.AddRange(users);
    }

    /// <summary>
    /// Seeds products in a specific category.
    /// </summary>
    public async Task SeedProductsByCategoryAsync(string category, int count, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(category);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

        _logger.LogInformation("Seeding {Count} products in category {Category}", count, category);

        var products = _dataFactory.CreateProducts(count, builder => builder.WithCategory(category)).ToList();
        
        await _dbContext.Products.AddRangeAsync(products, cancellationToken).ConfigureAwait(false);
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        _seededData.Products.AddRange(products);
    }

    /// <summary>
    /// Gets a user by username.
    /// </summary>
    public async Task<TestUser?> GetUserByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Username == username, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Gets a product by SKU.
    /// </summary>
    public async Task<TestProduct?> GetProductBySkuAsync(string sku, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Products
            .FirstOrDefaultAsync(p => p.Sku == sku, cancellationToken)
            .ConfigureAwait(false);
    }
}
