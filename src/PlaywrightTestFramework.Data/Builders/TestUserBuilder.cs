// TestUserBuilder.cs - Builder for generating test users

using PlaywrightTestFramework.Data.Configuration;
using PlaywrightTestFramework.Data.Constants;
using PlaywrightTestFramework.Data.Models;

namespace PlaywrightTestFramework.Data.Builders;

/// <summary>
/// Builder for generating test user data with fluent API.
/// </summary>
public class TestUserBuilder : BaseTestDataBuilder<TestUser>
{
    private string? _role;
    private bool? _isActive;
    private string? _emailDomain;

    /// <summary>
    /// Initializes a new instance of the <see cref="TestUserBuilder"/> class.
    /// </summary>
    /// <param name="options">Data generation options.</param>
    /// <param name="logger">Optional logger instance.</param>
    public TestUserBuilder(DataOptions options, ILogger<TestUserBuilder>? logger = null)
        : base(options, logger)
    {
    }

    /// <summary>
    /// Creates and configures the Faker instance for test users.
    /// </summary>
    protected override Faker<TestUser> CreateFaker()
    {
        var faker = new Faker<TestUser>(Locale);

        if (Seed.HasValue)
        {
            faker.UseSeed(Seed.Value);
        }

        return faker
            .RuleFor(u => u.Id, f => UseUniqueIdentifiers 
                ? GenerateUniqueId(DataConstants.Prefixes.TestUsername) 
                : f.Random.Guid().ToString())
            .RuleFor(u => u.FirstName, f => f.Name.FirstName())
            .RuleFor(u => u.LastName, f => f.Name.LastName())
            .RuleFor(u => u.Username, (f, u) => UseUniqueIdentifiers
                ? $"{DataConstants.Prefixes.TestUsername}{u.FirstName.ToLower()}-{f.Random.AlphaNumeric(6)}"
                : f.Internet.UserName(u.FirstName, u.LastName))
            .RuleFor(u => u.Email, (f, u) => UseUniqueIdentifiers
                ? $"{DataConstants.Prefixes.TestEmail}{u.Username}@{_emailDomain ?? "example.com"}"
                : f.Internet.Email(u.FirstName, u.LastName, _emailDomain))
            .RuleFor(u => u.Password, f => _role == DataConstants.TestUsers.AdminRole 
                ? $"Admin@{f.Random.AlphaNumeric(8)}" 
                : DataConstants.TestUsers.DefaultPassword)
            .RuleFor(u => u.PhoneNumber, f => f.Phone.PhoneNumber())
            .RuleFor(u => u.DateOfBirth, f => f.Date.Past(
                yearsToGoBack: DataConstants.Ranges.MaxAge - DataConstants.Ranges.MinAge,
                refDate: DateTime.UtcNow.AddYears(-DataConstants.Ranges.MinAge)))
            .RuleFor(u => u.Role, f => _role ?? DataConstants.TestUsers.DefaultRole)
            .RuleFor(u => u.IsActive, f => _isActive ?? true)
            .RuleFor(u => u.CreatedAt, f => DateTime.UtcNow)
            .RuleFor(u => u.Metadata, f => new Dictionary<string, object>
            {
                ["source"] = "TestDataBuilder",
                ["generatedAt"] = DateTime.UtcNow,
                ["locale"] = Locale
            });
    }

    /// <summary>
    /// Sets the role for the generated users.
    /// </summary>
    /// <param name="role">The role to assign.</param>
    /// <returns>The builder instance for method chaining.</returns>
    public TestUserBuilder WithRole(string role)
    {
        _role = role;
        Faker = CreateFaker();
        return this;
    }

    /// <summary>
    /// Generates an admin user.
    /// </summary>
    /// <returns>The builder instance for method chaining.</returns>
    public TestUserBuilder AsAdmin()
    {
        return WithRole(DataConstants.TestUsers.AdminRole);
    }

    /// <summary>
    /// Generates a guest user.
    /// </summary>
    /// <returns>The builder instance for method chaining.</returns>
    public TestUserBuilder AsGuest()
    {
        return WithRole(DataConstants.TestUsers.GuestRole);
    }

    /// <summary>
    /// Sets the active status for the generated users.
    /// </summary>
    /// <param name="isActive">Whether the user should be active.</param>
    /// <returns>The builder instance for method chaining.</returns>
    public TestUserBuilder WithActiveStatus(bool isActive)
    {
        _isActive = isActive;
        Faker = CreateFaker();
        return this;
    }

    /// <summary>
    /// Sets the email domain for the generated users.
    /// </summary>
    /// <param name="domain">The email domain (e.g., "example.com").</param>
    /// <returns>The builder instance for method chaining.</returns>
    public TestUserBuilder WithEmailDomain(string domain)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(domain);
        _emailDomain = domain;
        Faker = CreateFaker();
        return this;
    }

    /// <summary>
    /// Resets the builder to its default state.
    /// </summary>
    public override ITestDataBuilder<TestUser> Reset()
    {
        _role = null;
        _isActive = null;
        _emailDomain = null;
        return base.Reset();
    }
}
