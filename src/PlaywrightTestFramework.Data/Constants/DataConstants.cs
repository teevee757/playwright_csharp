// DataConstants.cs - Test data management constants

namespace PlaywrightTestFramework.Data.Constants;

/// <summary>
/// Constants specific to test data management and generation.
/// </summary>
public static class DataConstants
{
    /// <summary>
    /// Default values for test data generation.
    /// </summary>
    public static class Defaults
    {
        /// <summary>
        /// Default locale for data generation (en_US).
        /// </summary>
        public const string Locale = "en_US";

        /// <summary>
        /// Default seed for reproducible data generation.
        /// </summary>
        public const int Seed = 12345;

        /// <summary>
        /// Default number of items to generate in collections.
        /// </summary>
        public const int CollectionSize = 10;

        /// <summary>
        /// Minimum collection size.
        /// </summary>
        public const int MinCollectionSize = 1;

        /// <summary>
        /// Maximum collection size.
        /// </summary>
        public const int MaxCollectionSize = 1000;
    }

    /// <summary>
    /// Test user data constants.
    /// </summary>
    public static class TestUsers
    {
        /// <summary>
        /// Default test user password.
        /// </summary>
        public const string DefaultPassword = "Test@1234";

        /// <summary>
        /// Minimum password length.
        /// </summary>
        public const int MinPasswordLength = 8;

        /// <summary>
        /// Maximum password length.
        /// </summary>
        public const int MaxPasswordLength = 128;

        /// <summary>
        /// Default test user role.
        /// </summary>
        public const string DefaultRole = "User";

        /// <summary>
        /// Admin role name.
        /// </summary>
        public const string AdminRole = "Admin";

        /// <summary>
        /// Guest role name.
        /// </summary>
        public const string GuestRole = "Guest";
    }

    /// <summary>
    /// Test data prefixes for easy identification and cleanup.
    /// </summary>
    public static class Prefixes
    {
        /// <summary>
        /// Prefix for test user emails.
        /// </summary>
        public const string TestEmail = "test-";

        /// <summary>
        /// Prefix for test usernames.
        /// </summary>
        public const string TestUsername = "testuser-";

        /// <summary>
        /// Prefix for test company names.
        /// </summary>
        public const string TestCompany = "TestCo-";

        /// <summary>
        /// Prefix for test product names.
        /// </summary>
        public const string TestProduct = "TestProduct-";

        /// <summary>
        /// Prefix for test order IDs.
        /// </summary>
        public const string TestOrder = "TEST-ORD-";
    }

    /// <summary>
    /// Database cleanup constants.
    /// </summary>
    public static class Cleanup
    {
        /// <summary>
        /// Default cleanup timeout in milliseconds (10 seconds).
        /// </summary>
        public const int DefaultTimeoutMs = 10_000;

        /// <summary>
        /// Maximum cleanup timeout in milliseconds (60 seconds).
        /// </summary>
        public const int MaxTimeoutMs = 60_000;

        /// <summary>
        /// Batch size for bulk delete operations.
        /// </summary>
        public const int BatchSize = 100;

        /// <summary>
        /// Maximum age in hours for test data before automatic cleanup.
        /// </summary>
        public const int MaxAgeHours = 24;
    }

    /// <summary>
    /// Data validation constants.
    /// </summary>
    public static class Validation
    {
        /// <summary>
        /// Email regex pattern.
        /// </summary>
        public const string EmailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        /// <summary>
        /// Phone number regex pattern (US format).
        /// </summary>
        public const string PhonePattern = @"^\+?1?\d{10,14}$";

        /// <summary>
        /// URL regex pattern.
        /// </summary>
        public const string UrlPattern = @"^https?://[^\s/$.?#].[^\s]*$";

        /// <summary>
        /// Alphanumeric regex pattern.
        /// </summary>
        public const string AlphanumericPattern = @"^[a-zA-Z0-9]+$";
    }

    /// <summary>
    /// Test data file formats and extensions.
    /// </summary>
    public static class FileFormats
    {
        /// <summary>
        /// JSON file extension.
        /// </summary>
        public const string Json = ".json";

        /// <summary>
        /// CSV file extension.
        /// </summary>
        public const string Csv = ".csv";

        /// <summary>
        /// XML file extension.
        /// </summary>
        public const string Xml = ".xml";

        /// <summary>
        /// YAML file extension.
        /// </summary>
        public const string Yaml = ".yaml";
    }

    /// <summary>
    /// Common test data ranges.
    /// </summary>
    public static class Ranges
    {
        /// <summary>
        /// Minimum age for test users.
        /// </summary>
        public const int MinAge = 18;

        /// <summary>
        /// Maximum age for test users.
        /// </summary>
        public const int MaxAge = 100;

        /// <summary>
        /// Minimum price for test products.
        /// </summary>
        public const decimal MinPrice = 0.01m;

        /// <summary>
        /// Maximum price for test products.
        /// </summary>
        public const decimal MaxPrice = 999999.99m;

        /// <summary>
        /// Minimum quantity for test orders.
        /// </summary>
        public const int MinQuantity = 1;

        /// <summary>
        /// Maximum quantity for test orders.
        /// </summary>
        public const int MaxQuantity = 1000;
    }

    /// <summary>
    /// Database and Testcontainers constants.
    /// </summary>
    public static class Database
    {
        /// <summary>
        /// Default database provider (InMemory for fast tests).
        /// </summary>
        public const string DefaultProvider = "InMemory";

        /// <summary>
        /// SQL Server provider name.
        /// </summary>
        public const string SqlServer = "SqlServer";

        /// <summary>
        /// PostgreSQL provider name.
        /// </summary>
        public const string PostgreSql = "PostgreSQL";

        /// <summary>
        /// MySQL provider name.
        /// </summary>
        public const string MySql = "MySQL";

        /// <summary>
        /// SQLite provider name.
        /// </summary>
        public const string Sqlite = "SQLite";

        /// <summary>
        /// In-memory provider name.
        /// </summary>
        public const string InMemory = "InMemory";

        /// <summary>
        /// Default database name for tests.
        /// </summary>
        public const string DefaultDatabaseName = "TestDatabase";

        /// <summary>
        /// Default database username.
        /// </summary>
        public const string DefaultUsername = "testuser";

        /// <summary>
        /// Default database password.
        /// </summary>
        public const string DefaultPassword = "Test@1234!";

        /// <summary>
        /// Default command timeout in seconds.
        /// </summary>
        public const int DefaultCommandTimeoutSeconds = 30;

        /// <summary>
        /// Minimum command timeout in seconds.
        /// </summary>
        public const int MinCommandTimeoutSeconds = 5;

        /// <summary>
        /// Maximum command timeout in seconds.
        /// </summary>
        public const int MaxCommandTimeoutSeconds = 300;

        /// <summary>
        /// Default container startup timeout in seconds.
        /// </summary>
        public const int ContainerStartupTimeoutSeconds = 60;

        /// <summary>
        /// Default snapshot name prefix.
        /// </summary>
        public const string SnapshotPrefix = "test-snapshot-";

        /// <summary>
        /// Default seeding strategy (EfCore for LINQ-based seeding).
        /// </summary>
        public const string DefaultSeedingStrategy = "EfCore";

        /// <summary>
        /// EF Core / LINQ seeding strategy name.
        /// </summary>
        public const string SeedingStrategyEfCore = "EfCore";

        /// <summary>
        /// Raw SQL seeding strategy name.
        /// </summary>
        public const string SeedingStrategySql = "Sql";
    }

    /// <summary>
    /// Seed data constants.
    /// </summary>
    public static class SeedData
    {
        /// <summary>
        /// Default number of users to seed.
        /// </summary>
        public const int DefaultUserCount = 10;

        /// <summary>
        /// Default number of products to seed.
        /// </summary>
        public const int DefaultProductCount = 50;

        /// <summary>
        /// Default number of orders to seed.
        /// </summary>
        public const int DefaultOrderCount = 100;

        /// <summary>
        /// Seed data version for tracking schema changes.
        /// </summary>
        public const string Version = "1.0.0";
    }
}
