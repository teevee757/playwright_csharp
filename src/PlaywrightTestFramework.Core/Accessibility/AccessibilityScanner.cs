// AccessibilityScanner.cs - Accessibility testing using axe-core via Playwright

using System.Text.Json;

namespace PlaywrightTestFramework.Core.Accessibility;

/// <summary>
/// Runs accessibility scans on pages using axe-core injected via Playwright.
/// Reports WCAG violations with severity levels and remediation guidance.
/// </summary>
public class AccessibilityScanner(ILogger<AccessibilityScanner> logger)
{
    private readonly string _reportDir = Path.Combine("TestResults", "accessibility");

    /// <summary>
    /// Severity levels for accessibility violations.
    /// </summary>
    public enum Severity { Critical, Serious, Moderate, Minor }

    /// <summary>
    /// A single accessibility violation found on the page.
    /// </summary>
    public record AccessibilityViolation
    {
        public required string Id { get; init; }
        public required string Description { get; init; }
        public required Severity Impact { get; init; }
        public required string Help { get; init; }
        public string? HelpUrl { get; init; }
        public List<string> Tags { get; init; } = [];
        public List<ViolationNode> Nodes { get; init; } = [];
    }

    /// <summary>
    /// A specific DOM node that has a violation.
    /// </summary>
    public record ViolationNode
    {
        public required string Html { get; init; }
        public required string Target { get; init; }
        public string? FailureSummary { get; init; }
    }

    /// <summary>
    /// Result of an accessibility scan.
    /// </summary>
    public record ScanResult
    {
        public required string Url { get; init; }
        public DateTime ScannedAt { get; init; } = DateTime.UtcNow;
        public List<AccessibilityViolation> Violations { get; init; } = [];
        public int TotalViolations => Violations.Count;
        public int CriticalCount => Violations.Count(v => v.Impact == Severity.Critical);
        public int SeriousCount => Violations.Count(v => v.Impact == Severity.Serious);
        public int ModerateCount => Violations.Count(v => v.Impact == Severity.Moderate);
        public int MinorCount => Violations.Count(v => v.Impact == Severity.Minor);
        public bool Passed => Violations.Count == 0;
    }

    /// <summary>
    /// Scan configuration options.
    /// </summary>
    public record ScanOptions
    {
        /// <summary>WCAG standards to check (e.g. "wcag2a", "wcag2aa", "wcag21aa").</summary>
        public List<string> Standards { get; init; } = ["wcag2aa"];

        /// <summary>Rule IDs to exclude from the scan.</summary>
        public List<string> ExcludeRules { get; init; } = [];

        /// <summary>CSS selector to scope the scan to a specific region.</summary>
        public string? Scope { get; init; }

        /// <summary>Minimum severity to report. Violations below this are ignored.</summary>
        public Severity MinimumSeverity { get; init; } = Severity.Minor;
    }

    /// <summary>
    /// Runs an accessibility scan on the current page using axe-core.
    /// </summary>
    /// <param name="page">The Playwright page to scan.</param>
    /// <param name="options">Scan configuration.</param>
    /// <returns>Scan results with violations.</returns>
    public async Task<ScanResult> ScanPageAsync(IPage page, ScanOptions? options = null)
    {
        options ??= new ScanOptions();

        logger.LogInformation("Running accessibility scan on: {Url}", page.Url);

        // Inject axe-core and run the scan
        var axeScript = GetAxeCoreScript();
        await page.EvaluateAsync(axeScript);

        // Build axe configuration
        var axeConfig = BuildAxeConfig(options);

        // Run axe and get results
        var resultsJson = await page.EvaluateAsync<JsonElement>($@"
            async () => {{
                const config = {axeConfig};
                const context = {(options.Scope is not null ? $"'{options.Scope}'" : "document")};
                const results = await axe.run(context, config);
                return results;
            }}
        ");

        var violations = ParseViolations(resultsJson, options.MinimumSeverity);

        var result = new ScanResult
        {
            Url = page.Url,
            Violations = violations
        };

        if (violations.Count > 0)
        {
            logger.LogWarning(
                "Accessibility scan found {Count} violations: {Critical} critical, {Serious} serious, {Moderate} moderate, {Minor} minor",
                result.TotalViolations, result.CriticalCount, result.SeriousCount, result.ModerateCount, result.MinorCount);
        }
        else
        {
            logger.LogInformation("Accessibility scan passed: no violations found");
        }

        return result;
    }

    /// <summary>
    /// Generates an accessibility report and saves it to disk.
    /// </summary>
    /// <param name="result">Scan result to report.</param>
    /// <param name="testName">Name of the test for file naming.</param>
    /// <returns>Path to the generated report.</returns>
    public string GenerateReport(ScanResult result, string testName)
    {
        Directory.CreateDirectory(_reportDir);

        var safeName = string.Concat(testName.Select(c =>
            Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));

        var reportPath = Path.Combine(_reportDir, $"{safeName}-a11y.json");

        var json = JsonSerializer.Serialize(new
        {
            result.Url,
            result.ScannedAt,
            Summary = new
            {
                result.TotalViolations,
                result.CriticalCount,
                result.SeriousCount,
                result.ModerateCount,
                result.MinorCount,
                result.Passed
            },
            result.Violations
        }, new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        File.WriteAllText(reportPath, json);
        logger.LogInformation("Accessibility report saved: {Path}", reportPath);

        return reportPath;
    }

    /// <summary>
    /// Returns the axe-core library script for injection.
    /// In production, this would load from a bundled resource or CDN.
    /// </summary>
    private static string GetAxeCoreScript()
    {
        // This is a placeholder — in real usage, bundle axe-core.min.js as an embedded resource
        // or load from node_modules/axe-core/axe.min.js
        return @"
            if (typeof axe === 'undefined') {
                const script = document.createElement('script');
                script.src = 'https://cdnjs.cloudflare.com/ajax/libs/axe-core/4.9.1/axe.min.js';
                document.head.appendChild(script);
                await new Promise(resolve => script.onload = resolve);
            }
        ";
    }

    private static string BuildAxeConfig(ScanOptions options)
    {
        var tags = options.Standards.Count > 0
            ? $"runOnly: {{ type: 'tag', values: [{string.Join(",", options.Standards.Select(s => $"'{s}'"))}] }}"
            : "";

        var rules = options.ExcludeRules.Count > 0
            ? $"rules: {{ {string.Join(",", options.ExcludeRules.Select(r => $"'{r}': {{ enabled: false }}"))} }}"
            : "";

        var parts = new[] { tags, rules }.Where(p => !string.IsNullOrEmpty(p));
        return $"{{ {string.Join(", ", parts)} }}";
    }

    private static List<AccessibilityViolation> ParseViolations(JsonElement results, Severity minSeverity)
    {
        var violations = new List<AccessibilityViolation>();

        if (!results.TryGetProperty("violations", out var violationsArray))
            return violations;

        foreach (var v in violationsArray.EnumerateArray())
        {
            var impact = ParseSeverity(v.GetProperty("impact").GetString());
            if (impact < minSeverity)
                continue;

            var nodes = new List<ViolationNode>();
            if (v.TryGetProperty("nodes", out var nodesArray))
            {
                foreach (var node in nodesArray.EnumerateArray())
                {
                    nodes.Add(new ViolationNode
                    {
                        Html = node.TryGetProperty("html", out var html) ? html.GetString() ?? "" : "",
                        Target = node.TryGetProperty("target", out var target) ? target.ToString() : "",
                        FailureSummary = node.TryGetProperty("failureSummary", out var fs) ? fs.GetString() : null
                    });
                }
            }

            violations.Add(new AccessibilityViolation
            {
                Id = v.GetProperty("id").GetString() ?? "",
                Description = v.GetProperty("description").GetString() ?? "",
                Impact = impact,
                Help = v.GetProperty("help").GetString() ?? "",
                HelpUrl = v.TryGetProperty("helpUrl", out var helpUrl) ? helpUrl.GetString() : null,
                Tags = v.TryGetProperty("tags", out var tags)
                    ? tags.EnumerateArray().Select(t => t.GetString() ?? "").ToList()
                    : [],
                Nodes = nodes
            });
        }

        return violations;
    }

    private static Severity ParseSeverity(string? impact) => impact?.ToLowerInvariant() switch
    {
        "critical" => Severity.Critical,
        "serious" => Severity.Serious,
        "moderate" => Severity.Moderate,
        _ => Severity.Minor
    };
}
