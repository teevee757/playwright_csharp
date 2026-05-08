// BrowserConstants.cs - Browser module-specific constants

namespace PlaywrightTestFramework.Core.Constants;

/// <summary>
/// Constants specific to browser operations and management.
/// </summary>
public static class BrowserConstants
{
    /// <summary>
    /// Browser configuration defaults.
    /// </summary>
    public static class Defaults
    {
        /// <summary>
        /// Default browser type (Chromium).
        /// </summary>
        public const string Type = "Chromium";

        /// <summary>
        /// Default headless mode (true).
        /// </summary>
        public const bool Headless = true;

        /// <summary>
        /// Default slow motion delay in milliseconds (0 = no delay).
        /// </summary>
        public const int SlowMo = 0;

        /// <summary>
        /// Minimum slow motion delay (0 ms).
        /// </summary>
        public const int MinSlowMo = 0;

        /// <summary>
        /// Maximum slow motion delay (10 seconds).
        /// </summary>
        public const int MaxSlowMo = 10_000;
    }

    /// <summary>
    /// Supported browser types.
    /// </summary>
    public static class Types
    {
        /// <summary>
        /// Chromium browser type name.
        /// </summary>
        public const string Chromium = "Chromium";

        /// <summary>
        /// Firefox browser type name.
        /// </summary>
        public const string Firefox = "Firefox";

        /// <summary>
        /// WebKit browser type name.
        /// </summary>
        public const string Webkit = "Webkit";
    }

    /// <summary>
    /// Common mobile device names for emulation.
    /// </summary>
    public static class MobileDevices
    {
        /// <summary>
        /// iPhone 13 device name.
        /// </summary>
        public const string IPhone13 = "iPhone 13";

        /// <summary>
        /// iPhone 13 Pro device name.
        /// </summary>
        public const string IPhone13Pro = "iPhone 13 Pro";

        /// <summary>
        /// iPhone 13 Pro Max device name.
        /// </summary>
        public const string IPhone13ProMax = "iPhone 13 Pro Max";

        /// <summary>
        /// iPhone 14 device name.
        /// </summary>
        public const string IPhone14 = "iPhone 14";

        /// <summary>
        /// iPhone 14 Pro device name.
        /// </summary>
        public const string IPhone14Pro = "iPhone 14 Pro";

        /// <summary>
        /// Pixel 5 device name.
        /// </summary>
        public const string Pixel5 = "Pixel 5";

        /// <summary>
        /// Pixel 7 device name.
        /// </summary>
        public const string Pixel7 = "Pixel 7";

        /// <summary>
        /// Galaxy S9+ device name.
        /// </summary>
        public const string GalaxyS9Plus = "Galaxy S9+";

        /// <summary>
        /// iPad Pro device name.
        /// </summary>
        public const string IPadPro = "iPad Pro";

        /// <summary>
        /// iPad Mini device name.
        /// </summary>
        public const string IPadMini = "iPad Mini";
    }

    /// <summary>
    /// Browser launch arguments.
    /// </summary>
    public static class LaunchArgs
    {
        /// <summary>
        /// Disable GPU hardware acceleration.
        /// </summary>
        public const string DisableGpu = "--disable-gpu";

        /// <summary>
        /// Disable dev shm usage (useful in Docker).
        /// </summary>
        public const string DisableDevShmUsage = "--disable-dev-shm-usage";

        /// <summary>
        /// No sandbox mode (use with caution).
        /// </summary>
        public const string NoSandbox = "--no-sandbox";

        /// <summary>
        /// Disable setuid sandbox.
        /// </summary>
        public const string DisableSetuidSandbox = "--disable-setuid-sandbox";

        /// <summary>
        /// Start maximized.
        /// </summary>
        public const string StartMaximized = "--start-maximized";

        /// <summary>
        /// Disable extensions.
        /// </summary>
        public const string DisableExtensions = "--disable-extensions";

        /// <summary>
        /// Incognito mode.
        /// </summary>
        public const string Incognito = "--incognito";
    }

    /// <summary>
    /// Browser context options.
    /// </summary>
    public static class ContextOptions
    {
        /// <summary>
        /// Default user agent string prefix.
        /// </summary>
        public const string UserAgentPrefix = "PlaywrightTestFramework";

        /// <summary>
        /// Accept downloads by default.
        /// </summary>
        public const bool AcceptDownloads = true;

        /// <summary>
        /// Ignore HTTPS errors by default.
        /// </summary>
        public const bool IgnoreHttpsErrors = false;

        /// <summary>
        /// Enable JavaScript by default.
        /// </summary>
        public const bool JavaScriptEnabled = true;
    }

    /// <summary>
    /// Video recording settings.
    /// </summary>
    public static class Video
    {
        /// <summary>
        /// Default video width (1280 pixels).
        /// </summary>
        public const int DefaultWidth = 1280;

        /// <summary>
        /// Default video height (720 pixels).
        /// </summary>
        public const int DefaultHeight = 720;

        /// <summary>
        /// Video directory name.
        /// </summary>
        public const string DirectoryName = "videos";
    }

    /// <summary>
    /// Tracing settings.
    /// </summary>
    public static class Tracing
    {
        /// <summary>
        /// Trace directory name.
        /// </summary>
        public const string DirectoryName = "traces";

        /// <summary>
        /// Default trace file name pattern.
        /// </summary>
        public const string FileNamePattern = "trace-{0}.zip";

        /// <summary>
        /// Capture screenshots during tracing.
        /// </summary>
        public const bool CaptureScreenshots = true;

        /// <summary>
        /// Capture snapshots during tracing.
        /// </summary>
        public const bool CaptureSnapshots = true;
    }
}
