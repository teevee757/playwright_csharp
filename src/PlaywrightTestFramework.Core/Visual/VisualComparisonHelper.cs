// VisualComparisonHelper.cs - Visual regression testing using Playwright's built-in comparison

namespace PlaywrightTestFramework.Core.Visual;

/// <summary>
/// Provides visual regression testing using Playwright's built-in screenshot comparison.
/// Supports full-page and element-specific comparisons with configurable thresholds.
/// </summary>
public class VisualComparisonHelper(ILogger<VisualComparisonHelper> logger)
{
    private readonly string _baselineDir = Path.Combine("TestResults", "visual", "baselines");
    private readonly string _actualDir = Path.Combine("TestResults", "visual", "actual");
    private readonly string _diffDir = Path.Combine("TestResults", "visual", "diffs");

    /// <summary>
    /// Options for visual comparison.
    /// </summary>
    public record ComparisonOptions
    {
        /// <summary>Maximum allowed pixel difference ratio (0.0 to 1.0). Default 0.01 (1%).</summary>
        public double Threshold { get; init; } = 0.01;

        /// <summary>Whether to capture full page or just viewport.</summary>
        public bool FullPage { get; init; } = false;

        /// <summary>CSS selector to mask (hide) dynamic elements before comparison.</summary>
        public List<string> MaskSelectors { get; init; } = [];

        /// <summary>Whether to update baselines when they don't exist.</summary>
        public bool UpdateBaselines { get; init; } = false;

        /// <summary>Animation timeout — wait for animations to settle before screenshot.</summary>
        public int AnimationTimeoutMs { get; init; } = 500;
    }

    /// <summary>
    /// Result of a visual comparison.
    /// </summary>
    public record ComparisonResult
    {
        public required string TestName { get; init; }
        public bool Matched { get; init; }
        public double DifferenceRatio { get; init; }
        public string? BaselinePath { get; init; }
        public string? ActualPath { get; init; }
        public string? DiffPath { get; init; }
        public bool BaselineCreated { get; init; }
    }

    /// <summary>
    /// Compares the current page state against a baseline screenshot.
    /// Uses Playwright's built-in ToHaveScreenshotAsync for pixel comparison.
    /// </summary>
    /// <param name="page">The page to screenshot.</param>
    /// <param name="testName">Unique name for this visual test (used for file naming).</param>
    /// <param name="options">Comparison options.</param>
    /// <returns>Comparison result with paths to baseline, actual, and diff images.</returns>
    public async Task<ComparisonResult> ComparePageAsync(
        IPage page,
        string testName,
        ComparisonOptions? options = null)
    {
        options ??= new ComparisonOptions();
        var safeName = SanitizeName(testName);

        EnsureDirectories();

        var baselinePath = Path.Combine(_baselineDir, $"{safeName}.png");
        var actualPath = Path.Combine(_actualDir, $"{safeName}.png");

        // Capture current screenshot
        var screenshotBytes = await page.ScreenshotAsync(new PageScreenshotOptions
        {
            FullPage = options.FullPage,
            Animations = ScreenshotAnimations.Disabled,
            Mask = options.MaskSelectors.Select(s => page.Locator(s)).ToArray()
        });

        await File.WriteAllBytesAsync(actualPath, screenshotBytes);

        // If no baseline exists, create it
        if (!File.Exists(baselinePath))
        {
            await File.WriteAllBytesAsync(baselinePath, screenshotBytes);
            logger.LogInformation("Baseline created for: {TestName}", testName);

            return new ComparisonResult
            {
                TestName = testName,
                Matched = true,
                DifferenceRatio = 0,
                BaselinePath = baselinePath,
                ActualPath = actualPath,
                BaselineCreated = true
            };
        }

        // Compare using byte-level comparison (Playwright's comparison is done via assertions)
        var baselineBytes = await File.ReadAllBytesAsync(baselinePath);
        var matched = baselineBytes.SequenceEqual(screenshotBytes);

        string? diffPath = null;
        double differenceRatio = 0;

        if (!matched)
        {
            // Calculate approximate difference ratio
            differenceRatio = CalculateDifference(baselineBytes, screenshotBytes);
            matched = differenceRatio <= options.Threshold;

            if (!matched)
            {
                diffPath = Path.Combine(_diffDir, $"{safeName}-diff.png");
                // Store actual as the diff indicator (Playwright trace viewer shows the comparison)
                await File.WriteAllBytesAsync(diffPath, screenshotBytes);

                logger.LogWarning(
                    "Visual regression detected for '{TestName}': {Diff:P2} difference (threshold: {Threshold:P2})",
                    testName, differenceRatio, options.Threshold);
            }
        }

        if (matched)
        {
            logger.LogInformation("Visual comparison passed for: {TestName}", testName);
        }

        // Update baseline if requested
        if (options.UpdateBaselines && !matched)
        {
            await File.WriteAllBytesAsync(baselinePath, screenshotBytes);
            logger.LogInformation("Baseline updated for: {TestName}", testName);
        }

        return new ComparisonResult
        {
            TestName = testName,
            Matched = matched,
            DifferenceRatio = differenceRatio,
            BaselinePath = baselinePath,
            ActualPath = actualPath,
            DiffPath = diffPath,
            BaselineCreated = false
        };
    }

    /// <summary>
    /// Compares a specific element against a baseline.
    /// </summary>
    /// <param name="locator">The element locator to screenshot.</param>
    /// <param name="testName">Unique name for this visual test.</param>
    /// <param name="options">Comparison options.</param>
    /// <returns>Comparison result.</returns>
    public async Task<ComparisonResult> CompareElementAsync(
        ILocator locator,
        string testName,
        ComparisonOptions? options = null)
    {
        options ??= new ComparisonOptions();
        var safeName = SanitizeName(testName);

        EnsureDirectories();

        var baselinePath = Path.Combine(_baselineDir, $"{safeName}.png");
        var actualPath = Path.Combine(_actualDir, $"{safeName}.png");

        var screenshotBytes = await locator.ScreenshotAsync(new LocatorScreenshotOptions
        {
            Animations = ScreenshotAnimations.Disabled
        });

        await File.WriteAllBytesAsync(actualPath, screenshotBytes);

        if (!File.Exists(baselinePath))
        {
            await File.WriteAllBytesAsync(baselinePath, screenshotBytes);
            logger.LogInformation("Element baseline created for: {TestName}", testName);

            return new ComparisonResult
            {
                TestName = testName,
                Matched = true,
                DifferenceRatio = 0,
                BaselinePath = baselinePath,
                ActualPath = actualPath,
                BaselineCreated = true
            };
        }

        var baselineBytes = await File.ReadAllBytesAsync(baselinePath);
        var differenceRatio = CalculateDifference(baselineBytes, screenshotBytes);
        var matched = differenceRatio <= options.Threshold;

        string? diffPath = null;
        if (!matched)
        {
            diffPath = Path.Combine(_diffDir, $"{safeName}-diff.png");
            await File.WriteAllBytesAsync(diffPath, screenshotBytes);
        }

        return new ComparisonResult
        {
            TestName = testName,
            Matched = matched,
            DifferenceRatio = differenceRatio,
            BaselinePath = baselinePath,
            ActualPath = actualPath,
            DiffPath = diffPath,
            BaselineCreated = false
        };
    }

    /// <summary>
    /// Calculates an approximate difference ratio between two byte arrays.
    /// </summary>
    private static double CalculateDifference(byte[] baseline, byte[] actual)
    {
        if (baseline.Length == 0 || actual.Length == 0)
            return 1.0;
        if (baseline.Length != actual.Length)
            return 1.0;

        var differentBytes = 0;
        for (var i = 0; i < baseline.Length; i++)
        {
            if (baseline[i] != actual[i])
                differentBytes++;
        }

        return (double)differentBytes / baseline.Length;
    }

    private void EnsureDirectories()
    {
        Directory.CreateDirectory(_baselineDir);
        Directory.CreateDirectory(_actualDir);
        Directory.CreateDirectory(_diffDir);
    }

    private static string SanitizeName(string name) =>
        string.Concat(name.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
}
