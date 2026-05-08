// ApiRequestLogger.cs - Captures and logs API request/response details for debugging

using System.Text.Json;

namespace PlaywrightTestFramework.Api.Logging;

/// <summary>
/// Captures and logs API request/response details for debugging.
/// Stores a history of API calls made during a test for inclusion in reports.
/// </summary>
public class ApiRequestLogger(ILogger<ApiRequestLogger> logger)
{
    private readonly List<ApiCallRecord> _history = [];

    /// <summary>
    /// A recorded API call with request and response details.
    /// </summary>
    public record ApiCallRecord
    {
        public required string Method { get; init; }
        public required string Url { get; init; }
        public int StatusCode { get; init; }
        public Dictionary<string, string> RequestHeaders { get; init; } = [];
        public string? RequestBody { get; init; }
        public Dictionary<string, string> ResponseHeaders { get; init; } = [];
        public string? ResponseBody { get; init; }
        public TimeSpan Duration { get; init; }
        public DateTime Timestamp { get; init; } = DateTime.UtcNow;
        public bool Success { get; init; }
    }

    /// <summary>
    /// Logs an API response and adds it to the call history.
    /// </summary>
    /// <param name="method">HTTP method.</param>
    /// <param name="response">The Playwright API response.</param>
    /// <param name="duration">Time taken for the request.</param>
    /// <param name="requestBody">Optional request body for logging.</param>
    public async Task LogResponseAsync(
        string method,
        IAPIResponse response,
        TimeSpan duration,
        string? requestBody = null)
    {
        var responseBody = await response.TextAsync();

        var record = new ApiCallRecord
        {
            Method = method,
            Url = response.Url,
            StatusCode = response.Status,
            ResponseHeaders = response.Headers,
            ResponseBody = TruncateBody(responseBody),
            RequestBody = TruncateBody(requestBody),
            Duration = duration,
            Success = response.Ok
        };

        _history.Add(record);

        if (response.Ok)
        {
            logger.LogInformation(
                "API {Method} {Url} → {Status} ({Duration}ms)",
                method, response.Url, response.Status, duration.TotalMilliseconds);
        }
        else
        {
            logger.LogError(
                "API {Method} {Url} → {Status} ({Duration}ms)\nResponse: {Body}",
                method, response.Url, response.Status, duration.TotalMilliseconds,
                TruncateBody(responseBody, 500));
        }
    }

    /// <summary>
    /// Gets the full API call history for the current test.
    /// </summary>
    public IReadOnlyList<ApiCallRecord> GetHistory() => _history.AsReadOnly();

    /// <summary>
    /// Gets only failed API calls.
    /// </summary>
    public IEnumerable<ApiCallRecord> GetFailures() =>
        _history.Where(r => !r.Success);

    /// <summary>
    /// Clears the call history. Call at the start of each test.
    /// </summary>
    public void Clear() => _history.Clear();

    /// <summary>
    /// Generates a summary of all API calls for inclusion in test reports.
    /// </summary>
    public string GenerateSummary()
    {
        if (_history.Count == 0)
            return "No API calls recorded.";

        var lines = new List<string>
        {
            $"API Calls: {_history.Count} total, {_history.Count(r => r.Success)} passed, {_history.Count(r => !r.Success)} failed",
            ""
        };

        foreach (var call in _history)
        {
            var icon = call.Success ? "✓" : "✗";
            lines.Add($"  {icon} {call.Method} {call.Url} → {call.StatusCode} ({call.Duration.TotalMilliseconds:F0}ms)");
        }

        return string.Join(Environment.NewLine, lines);
    }

    /// <summary>
    /// Exports the call history as JSON for report attachments.
    /// </summary>
    public string ExportAsJson()
    {
        return JsonSerializer.Serialize(_history, new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
    }

    /// <summary>
    /// Truncates a response body for logging (avoids flooding logs with large payloads).
    /// </summary>
    private static string? TruncateBody(string? body, int maxLength = 2000)
    {
        if (body is null)
            return null;
        if (body.Length <= maxLength)
            return body;
        return $"{body[..maxLength]}... [truncated, {body.Length} total chars]";
    }
}
