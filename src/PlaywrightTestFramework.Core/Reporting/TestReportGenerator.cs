// TestReportGenerator.cs - Generates test execution reports in multiple formats

using System.Text;
using System.Text.Json;
using System.Xml.Linq;

namespace PlaywrightTestFramework.Core.Reporting;

/// <summary>
/// Generates test execution reports in HTML, JSON, and JUnit XML formats.
/// Includes execution summary with pass/fail counts and duration.
/// </summary>
public class TestReportGenerator(ILogger<TestReportGenerator> logger)
{
    private readonly string _outputDir = Path.Combine("TestResults", "reports");

    /// <summary>
    /// A single test result entry.
    /// </summary>
    public record TestResult
    {
        public required string Name { get; init; }
        public required string FullName { get; init; }
        public required TestOutcome Outcome { get; init; }
        public TimeSpan Duration { get; init; }
        public string? ErrorMessage { get; init; }
        public string? StackTrace { get; init; }
        public string? ScreenshotPath { get; init; }
        public string? TracePath { get; init; }
        public List<string> Tags { get; init; } = [];
        public DateTime StartTime { get; init; }
    }

    public enum TestOutcome { Passed, Failed, Skipped, Error }

    /// <summary>
    /// Generates all configured report formats.
    /// </summary>
    /// <param name="results">Test execution results.</param>
    /// <param name="suiteName">Name of the test suite.</param>
    /// <returns>Paths to generated report files.</returns>
    public List<string> GenerateAll(IEnumerable<TestResult> results, string suiteName = "Test Suite")
    {
        var resultList = results.ToList();
        Directory.CreateDirectory(_outputDir);

        var paths = new List<string>
        {
            GenerateJson(resultList, suiteName),
            GenerateJUnitXml(resultList, suiteName),
            GenerateHtml(resultList, suiteName)
        };

        logger.LogInformation("Generated {Count} reports in {Dir}", paths.Count, _outputDir);
        return paths;
    }

    /// <summary>
    /// Generates a JSON report.
    /// </summary>
    public string GenerateJson(List<TestResult> results, string suiteName)
    {
        var report = new
        {
            Suite = suiteName,
            GeneratedAt = DateTime.UtcNow,
            Summary = BuildSummary(results),
            Tests = results.Select(r => new
            {
                r.Name,
                r.FullName,
                Outcome = r.Outcome.ToString(),
                DurationMs = r.Duration.TotalMilliseconds,
                r.ErrorMessage,
                r.Tags,
                r.ScreenshotPath,
                r.TracePath
            })
        };

        var json = JsonSerializer.Serialize(report, new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        var path = Path.Combine(_outputDir, $"{SanitizeName(suiteName)}-report.json");
        File.WriteAllText(path, json);
        return path;
    }

    /// <summary>
    /// Generates a JUnit XML report for CI integration.
    /// </summary>
    public string GenerateJUnitXml(List<TestResult> results, string suiteName)
    {
        var summary = BuildSummary(results);

        var testSuite = new XElement("testsuite",
            new XAttribute("name", suiteName),
            new XAttribute("tests", summary.Total),
            new XAttribute("failures", summary.Failed),
            new XAttribute("errors", summary.Errors),
            new XAttribute("skipped", summary.Skipped),
            new XAttribute("time", summary.TotalDuration.TotalSeconds.ToString("F3")),
            new XAttribute("timestamp", DateTime.UtcNow.ToString("O")));

        foreach (var result in results)
        {
            var testCase = new XElement("testcase",
                new XAttribute("name", result.Name),
                new XAttribute("classname", result.FullName),
                new XAttribute("time", result.Duration.TotalSeconds.ToString("F3")));

            switch (result.Outcome)
            {
                case TestOutcome.Failed:
                    testCase.Add(new XElement("failure",
                        new XAttribute("message", result.ErrorMessage ?? "Test failed"),
                        result.StackTrace ?? ""));
                    break;
                case TestOutcome.Error:
                    testCase.Add(new XElement("error",
                        new XAttribute("message", result.ErrorMessage ?? "Test error"),
                        result.StackTrace ?? ""));
                    break;
                case TestOutcome.Skipped:
                    testCase.Add(new XElement("skipped",
                        new XAttribute("message", result.ErrorMessage ?? "Test skipped")));
                    break;
            }

            testSuite.Add(testCase);
        }

        var doc = new XDocument(new XDeclaration("1.0", "utf-8", null),
            new XElement("testsuites", testSuite));

        var path = Path.Combine(_outputDir, $"{SanitizeName(suiteName)}-junit.xml");
        doc.Save(path);
        return path;
    }

    /// <summary>
    /// Generates an HTML report with execution summary.
    /// </summary>
    public string GenerateHtml(List<TestResult> results, string suiteName)
    {
        var summary = BuildSummary(results);
        var sb = new StringBuilder();

        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html><head>");
        sb.AppendLine($"<title>{suiteName} - Test Report</title>");
        sb.AppendLine("<style>");
        sb.AppendLine("body{font-family:system-ui,-apple-system,sans-serif;margin:2rem;background:#f8f9fa}");
        sb.AppendLine("h1{color:#1a1a2e}");
        sb.AppendLine(".summary{display:flex;gap:1rem;margin:1rem 0}");
        sb.AppendLine(".card{padding:1rem;border-radius:8px;min-width:120px;text-align:center}");
        sb.AppendLine(".passed{background:#d4edda;color:#155724}");
        sb.AppendLine(".failed{background:#f8d7da;color:#721c24}");
        sb.AppendLine(".skipped{background:#fff3cd;color:#856404}");
        sb.AppendLine(".total{background:#d1ecf1;color:#0c5460}");
        sb.AppendLine("table{width:100%;border-collapse:collapse;margin:1rem 0;background:white;border-radius:8px;overflow:hidden;box-shadow:0 1px 3px rgba(0,0,0,0.1)}");
        sb.AppendLine("th,td{padding:0.75rem;text-align:left;border-bottom:1px solid #dee2e6}");
        sb.AppendLine("th{background:#343a40;color:white}");
        sb.AppendLine("tr:hover{background:#f5f5f5}");
        sb.AppendLine(".badge{padding:2px 8px;border-radius:4px;font-size:0.8rem;font-weight:bold}");
        sb.AppendLine(".badge-pass{background:#28a745;color:white}");
        sb.AppendLine(".badge-fail{background:#dc3545;color:white}");
        sb.AppendLine(".badge-skip{background:#ffc107;color:#333}");
        sb.AppendLine("</style></head><body>");

        sb.AppendLine($"<h1>🎭 {suiteName}</h1>");
        sb.AppendLine($"<p>Generated: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC | Duration: {summary.TotalDuration.TotalSeconds:F1}s</p>");

        // Summary cards
        sb.AppendLine("<div class='summary'>");
        sb.AppendLine($"<div class='card total'><h2>{summary.Total}</h2><p>Total</p></div>");
        sb.AppendLine($"<div class='card passed'><h2>{summary.Passed}</h2><p>Passed</p></div>");
        sb.AppendLine($"<div class='card failed'><h2>{summary.Failed}</h2><p>Failed</p></div>");
        sb.AppendLine($"<div class='card skipped'><h2>{summary.Skipped}</h2><p>Skipped</p></div>");
        sb.AppendLine("</div>");

        // Results table
        sb.AppendLine("<table><thead><tr><th>Test</th><th>Status</th><th>Duration</th><th>Error</th></tr></thead><tbody>");

        foreach (var result in results.OrderBy(r => r.Outcome == TestOutcome.Passed ? 1 : 0))
        {
            var badge = result.Outcome switch
            {
                TestOutcome.Passed => "<span class='badge badge-pass'>PASS</span>",
                TestOutcome.Failed => "<span class='badge badge-fail'>FAIL</span>",
                TestOutcome.Skipped => "<span class='badge badge-skip'>SKIP</span>",
                _ => "<span class='badge badge-fail'>ERROR</span>"
            };

            var error = result.ErrorMessage is not null
                ? $"<small>{System.Net.WebUtility.HtmlEncode(result.ErrorMessage[..Math.Min(result.ErrorMessage.Length, 200)])}</small>"
                : "-";

            sb.AppendLine($"<tr><td>{System.Net.WebUtility.HtmlEncode(result.Name)}</td><td>{badge}</td><td>{result.Duration.TotalSeconds:F2}s</td><td>{error}</td></tr>");
        }

        sb.AppendLine("</tbody></table>");
        sb.AppendLine("</body></html>");

        var path = Path.Combine(_outputDir, $"{SanitizeName(suiteName)}-report.html");
        File.WriteAllText(path, sb.ToString());
        return path;
    }

    private static ReportSummary BuildSummary(List<TestResult> results) => new()
    {
        Total = results.Count,
        Passed = results.Count(r => r.Outcome == TestOutcome.Passed),
        Failed = results.Count(r => r.Outcome == TestOutcome.Failed),
        Skipped = results.Count(r => r.Outcome == TestOutcome.Skipped),
        Errors = results.Count(r => r.Outcome == TestOutcome.Error),
        TotalDuration = results.Aggregate(TimeSpan.Zero, (sum, r) => sum + r.Duration)
    };

    private static string SanitizeName(string name) =>
        string.Concat(name.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));

    private record ReportSummary
    {
        public int Total { get; init; }
        public int Passed { get; init; }
        public int Failed { get; init; }
        public int Skipped { get; init; }
        public int Errors { get; init; }
        public TimeSpan TotalDuration { get; init; }
    }
}
