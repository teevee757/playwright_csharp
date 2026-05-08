// GlobalConstants.cs - Global constants used across all modules

namespace PlaywrightTestFramework.Core.Constants;

/// <summary>
/// Global constants used across all modules in the framework.
/// These are truly cross-cutting concerns shared by multiple modules.
/// Module-specific constants should be in their respective module's Constants folder.
/// </summary>
public static class GlobalConstants
{
    /// <summary>
    /// Default timeout values in milliseconds.
    /// </summary>
    public static class Timeouts
    {
        /// <summary>
        /// Default timeout for general operations (30 seconds).
        /// </summary>
        public const int DefaultMs = 30_000;

        /// <summary>
        /// Default navigation timeout (30 seconds).
        /// </summary>
        public const int NavigationMs = 30_000;

        /// <summary>
        /// Short timeout for quick operations (5 seconds).
        /// </summary>
        public const int ShortMs = 5_000;

        /// <summary>
        /// Long timeout for slow operations (60 seconds).
        /// </summary>
        public const int LongMs = 60_000;
    }

    /// <summary>
    /// Default viewport dimensions.
    /// </summary>
    public static class Viewport
    {
        /// <summary>
        /// Default viewport width (1280 pixels).
        /// </summary>
        public const int DefaultWidth = 1280;

        /// <summary>
        /// Default viewport height (720 pixels).
        /// </summary>
        public const int DefaultHeight = 720;

        /// <summary>
        /// Minimum viewport width (320 pixels).
        /// </summary>
        public const int MinWidth = 320;

        /// <summary>
        /// Maximum viewport width (7680 pixels - 8K).
        /// </summary>
        public const int MaxWidth = 7680;

        /// <summary>
        /// Minimum viewport height (240 pixels).
        /// </summary>
        public const int MinHeight = 240;

        /// <summary>
        /// Maximum viewport height (4320 pixels - 8K).
        /// </summary>
        public const int MaxHeight = 4320;
    }

    /// <summary>
    /// Localization and internationalization constants.
    /// </summary>
    public static class Localization
    {
        /// <summary>
        /// Default locale (en-US).
        /// </summary>
        public const string DefaultLocale = "en-US";

        /// <summary>
        /// Default timezone (America/New_York).
        /// </summary>
        public const string DefaultTimezone = "America/New_York";
    }

    /// <summary>
    /// Configuration section names used across modules.
    /// </summary>
    public static class ConfigSections
    {
        /// <summary>
        /// Browser configuration section name.
        /// </summary>
        public const string Browser = "Browser";

        /// <summary>
        /// API configuration section name.
        /// </summary>
        public const string Api = "Api";

        /// <summary>
        /// Authentication configuration section name.
        /// </summary>
        public const string Authentication = "Authentication";

        /// <summary>
        /// Database configuration section name.
        /// </summary>
        public const string Database = "Database";

        /// <summary>
        /// Logging configuration section name.
        /// </summary>
        public const string Logging = "Logging";

        /// <summary>
        /// Parallel execution configuration section name.
        /// </summary>
        public const string Parallel = "Parallel";

        /// <summary>
        /// Reporting configuration section name.
        /// </summary>
        public const string Reporting = "Reporting";

        /// <summary>
        /// Test data management configuration section name.
        /// </summary>
        public const string Data = "Data";
    }

    /// <summary>
    /// Environment variable names used across modules.
    /// </summary>
    public static class EnvironmentVariables
    {
        /// <summary>
        /// API base URL environment variable.
        /// </summary>
        public const string ApiBaseUrl = "API_BASE_URL";

        /// <summary>
        /// API key environment variable.
        /// </summary>
        public const string ApiKey = "API_KEY";

        /// <summary>
        /// API secret environment variable.
        /// </summary>
        public const string ApiSecret = "API_SECRET";

        /// <summary>
        /// Database connection string environment variable.
        /// </summary>
        public const string DbConnectionString = "DB_CONNECTION_STRING";

        /// <summary>
        /// Authentication username environment variable.
        /// </summary>
        public const string AuthUsername = "AUTH_USERNAME";

        /// <summary>
        /// Authentication password environment variable.
        /// </summary>
        public const string AuthPassword = "AUTH_PASSWORD";

        /// <summary>
        /// Enable visual regression testing environment variable.
        /// </summary>
        public const string EnableVisualRegression = "ENABLE_VISUAL_REGRESSION";

        /// <summary>
        /// Enable accessibility tests environment variable.
        /// </summary>
        public const string EnableAccessibilityTests = "ENABLE_ACCESSIBILITY_TESTS";
    }

    /// <summary>
    /// Common file and directory paths used across modules.
    /// </summary>
    public static class Paths
    {
        /// <summary>
        /// Screenshots directory name.
        /// </summary>
        public const string Screenshots = "screenshots";

        /// <summary>
        /// Videos directory name.
        /// </summary>
        public const string Videos = "videos";

        /// <summary>
        /// Traces directory name.
        /// </summary>
        public const string Traces = "traces";

        /// <summary>
        /// Reports directory name.
        /// </summary>
        public const string Reports = "reports";

        /// <summary>
        /// Test data directory name.
        /// </summary>
        public const string TestData = "test-data";
    }

    /// <summary>
    /// Retry and resilience constants used across modules.
    /// </summary>
    public static class Retry
    {
        /// <summary>
        /// Default maximum retry attempts.
        /// </summary>
        public const int DefaultMaxAttempts = 3;

        /// <summary>
        /// Default retry delay in milliseconds.
        /// </summary>
        public const int DefaultDelayMs = 1_000;

        /// <summary>
        /// Maximum retry attempts allowed.
        /// </summary>
        public const int MaxAttempts = 10;
    }

    /// <summary>
    /// Wait strategy constants for polling and retries.
    /// </summary>
    public static class WaitStrategy
    {
        /// <summary>
        /// Default polling interval in milliseconds (100ms).
        /// </summary>
        public const int DefaultPollIntervalMs = 100;

        /// <summary>
        /// Short polling interval in milliseconds (50ms).
        /// </summary>
        public const int ShortPollIntervalMs = 50;

        /// <summary>
        /// Long polling interval in milliseconds (500ms).
        /// </summary>
        public const int LongPollIntervalMs = 500;

        /// <summary>
        /// Common loading spinner selectors.
        /// </summary>
        public const string LoadingSpinnerSelectors = ".loading, .spinner, [data-testid='loading']";

        /// <summary>
        /// Common success message selectors.
        /// </summary>
        public const string SuccessMessageSelectors = ".success, .alert-success, [data-testid='success']";

        /// <summary>
        /// Common error message selectors.
        /// </summary>
        public const string ErrorMessageSelectors = ".error, .alert-error, [data-testid='error']";
    }
}
