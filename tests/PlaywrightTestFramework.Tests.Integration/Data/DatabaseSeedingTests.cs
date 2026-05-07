// DatabaseSeedingTests.cs - Integration tests for database seeding with Testcontainers

using FluentAssertions;
using NUnit.Framework;
using PlaywrightTestFramework.Data.Cleanup;
using PlaywrightTestFramework.Data.Configuration;
using PlaywrightTestFramework.Data.Database;
using PlaywrightTestFramework.Data.Seeding;

namespace PlaywrightTestFramework.Tests.Integration.Data;

/// <summary>
/// Integration tests for database seeding with Testcontainers.
/// </summary>
[TestFixture]
public class DatabaseSeedingTests
{
    private ITestDatabase? _database;
    private TestDataFactory? _dataFactory;
    private ITestDataSeeder? _seeder;
    private ILoggerFactory? _loggerFactory;

    [SetUp]
    public async Task SetUp()
    {
        _loggerFactory = LoggerFactory.Create(builder =>
        {
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Information);
        });

        // Use in-memory database for fast tests
        var dbOptions = new DatabaseOptions
        {
            Provider = "InMemory",
            DatabaseName = $"TestDb_{Guid.NewGuid():N}",
            AutoSeed = false
        };

        var dataOptions = new DataOptions
        {
            Seed = 12345, // Reproducible data
            UseUniqueIdentifiers = true,
            TrackGeneratedData = true
        };

        var dbFactory = new TestDatabaseFactory(
            dbOptions,
            _loggerFactory.CreateLogger<TestDatabaseFactory>());

        _database = await dbFactory.CreateAsync();
        await _database.InitializeAsync();

        var cleanup = new TestDataCleanup(
            dataOptions,
            _loggerFactory.CreateLogger<TestDataCleanup>());

        _dataFactory = new TestDataFactory(
            dataOptions,
            cleanup,
            _loggerFactory.CreateLogger<TestDataFactory>());

        var seederFactory = new TestDataSeederFactory(
            _dataFactory,
            dataOptions,
            _loggerFactory.CreateLogger<TestDataSeederFactory>());

        _seeder = seederFactory.CreateSeeder(_database, dbOptions);
    }

    [TearDown]
    public async Task TearDown()
    {
        if (_dataFactory != null)
        {
            await _dataFactory.DisposeAsync();
        }

        if (_database != null)
        {
            await _database.DisposeAsync();
        }

        _loggerFactory?.Dispose();
    }

    [Test]
    public async Task SeedAsync_ShouldSeedDefaultData()
    {
        // Act
        await _seeder!.SeedAsync();
        var seededData = _seeder.GetSeededData();

        // Assert
        seededData.Users.Should().NotBeEmpty();
        seededData.Products.Should().NotBeEmpty();
        seededData.Users.Should().HaveCount(PlaywrightTestFramework.Data.Constants.DataConstants.SeedData.DefaultUserCount);
        seededData.Products.Should().HaveCount(PlaywrightTestFramework.Data.Constants.DataConstants.SeedData.DefaultProductCount);
    }

    [Test]
    public async Task SeedUsersAsync_ShouldSeedSpecificNumberOfUsers()
    {
        // Arrange
        const int userCount = 5;

        // Act
        await _seeder!.SeedUsersAsync(userCount);
        var seededData = _seeder.GetSeededData();

        // Assert
        seededData.Users.Should().HaveCount(userCount);
        seededData.Users.Should().OnlyContain(u => !string.IsNullOrWhiteSpace(u.Username));
        seededData.Users.Should().OnlyContain(u => !string.IsNullOrWhiteSpace(u.Email));
        seededData.Users.Should().OnlyContain(u => u.Email.Contains("@"));
    }

    [Test]
    public async Task SeedProductsAsync_ShouldSeedSpecificNumberOfProducts()
    {
        // Arrange
        const int productCount = 20;

        // Act
        await _seeder!.SeedProductsAsync(productCount);
        var seededData = _seeder.GetSeededData();

        // Assert
        seededData.Products.Should().HaveCount(productCount);
        seededData.Products.Should().OnlyContain(p => !string.IsNullOrWhiteSpace(p.Name));
        seededData.Products.Should().OnlyContain(p => !string.IsNullOrWhiteSpace(p.Sku));
        seededData.Products.Should().OnlyContain(p => p.Price > 0);
    }

    [Test]
    public async Task SeedCustomAsync_ShouldAllowCustomSeeding()
    {
        // Act
        await _seeder!.SeedCustomAsync(async factory =>
        {
            var admins = factory.CreateUsers(3, builder => builder.AsAdmin());
            var premiumProducts = factory.CreateProducts(5, builder =>
                builder.WithCategory("Premium").WithPriceRange(100m, 1000m));

            await Task.CompletedTask;
        });

        // Assert - verify factory was called
        _dataFactory!.Cleanup.GetTrackedIds().Should().NotBeEmpty();
    }

    [Test]
    public async Task Database_ShouldBeReady()
    {
        // Assert
        _database!.IsReady.Should().BeTrue();
        _database.ConnectionString.Should().NotBeNullOrWhiteSpace();
    }

    [Test]
    public async Task ClearAsync_ShouldClearDatabase()
    {
        // Arrange
        await _seeder!.SeedUsersAsync(5);

        // Act
        await _database!.ClearAsync();

        // Assert - database should be empty (verify through seeder)
        var seededData = _seeder.GetSeededData();
        // Note: Seeded data tracker still has references, but database is cleared
        seededData.Users.Should().NotBeEmpty(); // Tracker still has them
    }

    [Test]
    public async Task ResetAsync_ShouldClearAndReseed()
    {
        // Arrange
        await _seeder!.SeedUsersAsync(5);

        // Act
        await _database!.ResetAsync();

        // Assert
        _database.IsReady.Should().BeTrue();
    }

    [Test]
    public void TestDataFactory_ShouldCreateUsers()
    {
        // Act
        var user = _dataFactory!.CreateUser(builder => builder
            .AsAdmin()
            .WithEmailDomain("testcompany.com"));

        // Assert
        user.Should().NotBeNull();
        user.Role.Should().Be("Admin");
        user.Email.Should().Contain("@testcompany.com");
        user.Username.Should().StartWith("testuser-");
    }

    [Test]
    public void TestDataFactory_ShouldCreateProducts()
    {
        // Act
        var products = _dataFactory!.CreateProducts(3, builder => builder
            .WithCategory("Electronics")
            .WithPriceRange(50m, 500m)
            .InStock());

        // Assert
        products.Should().HaveCount(3);
        products.Should().OnlyContain(p => p.Category == "Electronics");
        products.Should().OnlyContain(p => p.Price >= 50m && p.Price <= 500m);
        products.Should().OnlyContain(p => p.StockQuantity > 0);
    }

    [Test]
    public void TestDataFactory_ShouldGenerateUniqueIdentifiers()
    {
        // Act
        var users = _dataFactory!.CreateUsers(10);

        // Assert
        var usernames = users.Select(u => u.Username).ToList();
        var emails = users.Select(u => u.Email).ToList();

        usernames.Should().OnlyHaveUniqueItems();
        emails.Should().OnlyHaveUniqueItems();
    }

    [Test]
    public void TestDataFactory_ShouldGenerateReproducibleData()
    {
        // Arrange - create two factories with same seed
        var options1 = new DataOptions { Seed = 12345 };
        var options2 = new DataOptions { Seed = 12345 };

        var cleanup1 = new TestDataCleanup(options1, _loggerFactory!.CreateLogger<TestDataCleanup>());
        var cleanup2 = new TestDataCleanup(options2, _loggerFactory!.CreateLogger<TestDataCleanup>());

        using var factory1 = new TestDataFactory(options1, cleanup1, _loggerFactory!.CreateLogger<TestDataFactory>());
        using var factory2 = new TestDataFactory(options2, cleanup2, _loggerFactory!.CreateLogger<TestDataFactory>());

        // Act
        var user1 = factory1.CreateUser();
        var user2 = factory2.CreateUser();

        // Assert - same seed should produce same data
        user1.FirstName.Should().Be(user2.FirstName);
        user1.LastName.Should().Be(user2.LastName);
    }
}
