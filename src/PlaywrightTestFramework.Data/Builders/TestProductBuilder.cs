// TestProductBuilder.cs - Builder for generating test products

using PlaywrightTestFramework.Data.Configuration;
using PlaywrightTestFramework.Data.Constants;
using PlaywrightTestFramework.Data.Models;

namespace PlaywrightTestFramework.Data.Builders;

/// <summary>
/// Builder for generating test product data with fluent API.
/// </summary>
public class TestProductBuilder : BaseTestDataBuilder<TestProduct>
{
    private string? _category;
    private decimal? _minPrice;
    private decimal? _maxPrice;
    private bool? _inStock;

    /// <summary>
    /// Initializes a new instance of the <see cref="TestProductBuilder"/> class.
    /// </summary>
    /// <param name="options">Data generation options.</param>
    /// <param name="logger">Optional logger instance.</param>
    public TestProductBuilder(DataOptions options, ILogger<TestProductBuilder>? logger = null)
        : base(options, logger)
    {
    }

    /// <summary>
    /// Creates and configures the Faker instance for test products.
    /// </summary>
    protected override Faker<TestProduct> CreateFaker()
    {
        var faker = new Faker<TestProduct>(Locale);

        if (Seed.HasValue)
        {
            faker.UseSeed(Seed.Value);
        }

        var minPrice = _minPrice ?? DataConstants.Ranges.MinPrice;
        var maxPrice = _maxPrice ?? DataConstants.Ranges.MaxPrice;

        return faker
            .RuleFor(p => p.Id, f => UseUniqueIdentifiers
                ? GenerateUniqueId(DataConstants.Prefixes.TestProduct)
                : f.Random.Guid().ToString())
            .RuleFor(p => p.Name, f => UseUniqueIdentifiers
                ? $"{DataConstants.Prefixes.TestProduct}{f.Commerce.ProductName()}"
                : f.Commerce.ProductName())
            .RuleFor(p => p.Description, f => f.Commerce.ProductDescription())
            .RuleFor(p => p.Sku, f => f.Commerce.Ean13())
            .RuleFor(p => p.Price, f => f.Random.Decimal(minPrice, maxPrice))
            .RuleFor(p => p.Category, f => _category ?? f.Commerce.Categories(1)[0])
            .RuleFor(p => p.StockQuantity, f => _inStock.HasValue
                ? (_inStock.Value ? f.Random.Int(1, DataConstants.Ranges.MaxQuantity) : 0)
                : f.Random.Int(0, DataConstants.Ranges.MaxQuantity))
            .RuleFor(p => p.IsActive, f => true)
            .RuleFor(p => p.ImageUrl, f => f.Image.PicsumUrl())
            .RuleFor(p => p.Tags, f => f.Commerce.Categories(f.Random.Int(1, 5)).ToList())
            .RuleFor(p => p.CreatedAt, f => DateTime.UtcNow)
            .RuleFor(p => p.Metadata, f => new Dictionary<string, object>
            {
                ["source"] = "TestDataBuilder",
                ["generatedAt"] = DateTime.UtcNow,
                ["locale"] = Locale
            });
    }

    /// <summary>
    /// Sets the category for the generated products.
    /// </summary>
    /// <param name="category">The product category.</param>
    /// <returns>The builder instance for method chaining.</returns>
    public TestProductBuilder WithCategory(string category)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(category);
        _category = category;
        Faker = CreateFaker();
        return this;
    }

    /// <summary>
    /// Sets the price range for the generated products.
    /// </summary>
    /// <param name="minPrice">Minimum price.</param>
    /// <param name="maxPrice">Maximum price.</param>
    /// <returns>The builder instance for method chaining.</returns>
    public TestProductBuilder WithPriceRange(decimal minPrice, decimal maxPrice)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(minPrice);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(maxPrice, minPrice);

        _minPrice = minPrice;
        _maxPrice = maxPrice;
        Faker = CreateFaker();
        return this;
    }

    /// <summary>
    /// Generates products that are in stock.
    /// </summary>
    /// <returns>The builder instance for method chaining.</returns>
    public TestProductBuilder InStock()
    {
        _inStock = true;
        Faker = CreateFaker();
        return this;
    }

    /// <summary>
    /// Generates products that are out of stock.
    /// </summary>
    /// <returns>The builder instance for method chaining.</returns>
    public TestProductBuilder OutOfStock()
    {
        _inStock = false;
        Faker = CreateFaker();
        return this;
    }

    /// <summary>
    /// Resets the builder to its default state.
    /// </summary>
    public override ITestDataBuilder<TestProduct> Reset()
    {
        _category = null;
        _minPrice = null;
        _maxPrice = null;
        _inStock = null;
        return base.Reset();
    }
}
