// NetworkMocker.cs - Network request mocking using Playwright route interception

using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using JsonNamingPolicy = System.Text.Json.JsonNamingPolicy;
using JsonSerializer = System.Text.Json.JsonSerializer;
using JsonSerializerOptions = System.Text.Json.JsonSerializerOptions;

namespace PlaywrightTestFramework.Mocks;

/// <summary>
/// Intercepts and mocks network requests using Playwright's route API.
/// Supports URL pattern matching, method filtering, and configurable mock responses.
/// </summary>
public class NetworkMocker(ILogger<NetworkMocker> logger)
{
    private readonly List<MockRoute> _routes = [];
    private readonly List<InterceptedRequest> _intercepted = [];

    /// <summary>
    /// Definition of a mock route.
    /// </summary>
    public record MockRoute
    {
        /// <summary>URL pattern to match (glob or regex string).</summary>
        public required string UrlPattern { get; init; }

        /// <summary>HTTP method to match. Null matches all methods.</summary>
        public string? Method { get; init; }

        /// <summary>Response status code.</summary>
        public int StatusCode { get; init; } = 200;

        /// <summary>Response body (string or will be JSON-serialized).</summary>
        public string? Body { get; init; }

        /// <summary>Response headers.</summary>
        public Dictionary<string, string> Headers { get; init; } = new()
        {
            ["Content-Type"] = "application/json"
        };

        /// <summary>Optional delay before responding (simulates network latency).</summary>
        public int DelayMs { get; init; } = 0;

        /// <summary>Whether to abort the request instead of mocking.</summary>
        public bool Abort { get; init; } = false;

        /// <summary>Number of times this mock has been matched.</summary>
        public int MatchCount { get; set; } = 0;
    }

    /// <summary>
    /// A recorded intercepted request.
    /// </summary>
    public record InterceptedRequest
    {
        public required string Url { get; init; }
        public required string Method { get; init; }
        public bool WasMocked { get; init; }
        public DateTime Timestamp { get; init; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Registers a mock route and applies it to the page/context.
    /// </summary>
    /// <param name="page">The page to apply the mock to.</param>
    /// <param name="route">The mock route definition.</param>
    public async Task MockAsync(IPage page, MockRoute route)
    {
        _routes.Add(route);

        await page.RouteAsync(route.UrlPattern, async routeHandler =>
        {
            var request = routeHandler.Request;

            // Check method filter
            if (route.Method is not null &&
                !request.Method.Equals(route.Method, StringComparison.OrdinalIgnoreCase))
            {
                await routeHandler.ContinueAsync();
                return;
            }

            _intercepted.Add(new InterceptedRequest
            {
                Url = request.Url,
                Method = request.Method,
                WasMocked = true
            });

            route.MatchCount++;

            if (route.Abort)
            {
                logger.LogInformation("Aborting request: {Method} {Url}", request.Method, request.Url);
                await routeHandler.AbortAsync();
                return;
            }

            if (route.DelayMs > 0)
            {
                await Task.Delay(route.DelayMs);
            }

            logger.LogInformation(
                "Mocking response: {Method} {Url} → {Status}",
                request.Method, request.Url, route.StatusCode);

            await routeHandler.FulfillAsync(new RouteFulfillOptions
            {
                Status = route.StatusCode,
                Body = route.Body,
                Headers = route.Headers
            });
        });
    }

    /// <summary>
    /// Registers a mock that returns a JSON response.
    /// </summary>
    /// <typeparam name="T">Type of the response body.</typeparam>
    /// <param name="page">The page to apply the mock to.</param>
    /// <param name="urlPattern">URL pattern to match.</param>
    /// <param name="responseBody">Object to serialize as JSON response.</param>
    /// <param name="statusCode">HTTP status code.</param>
    /// <param name="method">HTTP method to match (null = all).</param>
    public async Task MockJsonAsync<T>(
        IPage page,
        string urlPattern,
        T responseBody,
        int statusCode = 200,
        string? method = null)
    {
        var json = JsonSerializer.Serialize(responseBody, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await MockAsync(page, new MockRoute
        {
            UrlPattern = urlPattern,
            Method = method,
            StatusCode = statusCode,
            Body = json,
            Headers = new() { ["Content-Type"] = "application/json" }
        });
    }

    /// <summary>
    /// Registers a mock that returns an error response.
    /// </summary>
    public async Task MockErrorAsync(
        IPage page,
        string urlPattern,
        int statusCode = 500,
        string? errorMessage = null,
        string? method = null)
    {
        var body = JsonSerializer.Serialize(new { error = errorMessage ?? "Internal Server Error" });

        await MockAsync(page, new MockRoute
        {
            UrlPattern = urlPattern,
            Method = method,
            StatusCode = statusCode,
            Body = body
        });
    }

    /// <summary>
    /// Registers a mock that aborts the request (simulates network failure).
    /// </summary>
    public async Task MockNetworkFailureAsync(IPage page, string urlPattern)
    {
        await MockAsync(page, new MockRoute
        {
            UrlPattern = urlPattern,
            Abort = true
        });
    }

    /// <summary>
    /// Loads mock definitions from a JSON file.
    /// </summary>
    /// <param name="page">The page to apply mocks to.</param>
    /// <param name="filePath">Path to the JSON mock definitions file.</param>
    public async Task LoadFromFileAsync(IPage page, string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Mock definitions file not found: {filePath}");

        var json = await File.ReadAllTextAsync(filePath);
        var routes = JsonSerializer.Deserialize<List<MockRoute>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? [];

        logger.LogInformation("Loading {Count} mock routes from {Path}", routes.Count, filePath);

        foreach (var route in routes)
        {
            await MockAsync(page, route);
        }
    }

    /// <summary>
    /// Gets all intercepted requests.
    /// </summary>
    public IReadOnlyList<InterceptedRequest> GetInterceptedRequests() => _intercepted.AsReadOnly();

    /// <summary>
    /// Gets the number of times a specific mock was matched.
    /// </summary>
    public int GetMatchCount(string urlPattern) =>
        _routes.Where(r => r.UrlPattern == urlPattern).Sum(r => r.MatchCount);

    /// <summary>
    /// Clears all registered mocks and intercepted request history.
    /// </summary>
    public void Clear()
    {
        _routes.Clear();
        _intercepted.Clear();
    }
}
