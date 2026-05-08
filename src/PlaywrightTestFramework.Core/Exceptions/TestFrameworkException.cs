// TestFrameworkException.cs - Base exception and hierarchy for the test framework

namespace PlaywrightTestFramework.Core.Exceptions;

/// <summary>
/// Base exception for all test framework exceptions.
/// Distinguishes framework errors from test assertion failures.
/// </summary>
public class TestFrameworkException(string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    /// <summary>
    /// Additional context about what the framework was doing when the error occurred.
    /// </summary>
    public string? Context { get; init; }

    /// <summary>
    /// The page URL at the time of the error, if available.
    /// </summary>
    public string? PageUrl { get; init; }
}

/// <summary>
/// Thrown when an element cannot be found on the page.
/// </summary>
public class ElementNotFoundException(string selector, string? context = null, Exception? innerException = null)
    : TestFrameworkException(
        $"Element not found: '{selector}'{(context is not null ? $" while {context}" : "")}",
        innerException)
{
    /// <summary>
    /// The selector that failed to match.
    /// </summary>
    public string Selector { get; } = selector;
}

/// <summary>
/// Thrown when an operation times out waiting for a condition.
/// </summary>
public class TestTimeoutException(string operation, TimeSpan timeout, Exception? innerException = null)
    : TestFrameworkException(
        $"Timeout after {timeout.TotalSeconds:F1}s waiting for: {operation}",
        innerException)
{
    /// <summary>
    /// The operation that timed out.
    /// </summary>
    public string Operation { get; } = operation;

    /// <summary>
    /// The timeout duration that was exceeded.
    /// </summary>
    public TimeSpan Timeout { get; } = timeout;
}

/// <summary>
/// Thrown when navigation fails (page load error, wrong URL, etc.).
/// </summary>
public class NavigationException(string url, string reason, Exception? innerException = null)
    : TestFrameworkException(
        $"Navigation failed to '{url}': {reason}",
        innerException)
{
    /// <summary>
    /// The URL that failed to load.
    /// </summary>
    public string Url { get; } = url;

    /// <summary>
    /// The reason navigation failed.
    /// </summary>
    public string Reason { get; } = reason;
}

/// <summary>
/// Thrown when an API call fails with an unexpected status code or error.
/// </summary>
public class ApiException(string method, string url, int statusCode, string? responseBody = null, Exception? innerException = null)
    : TestFrameworkException(
        $"API {method} {url} failed with status {statusCode}",
        innerException)
{
    /// <summary>
    /// The HTTP method used.
    /// </summary>
    public string Method { get; } = method;

    /// <summary>
    /// The request URL.
    /// </summary>
    public string Url { get; } = url;

    /// <summary>
    /// The HTTP status code returned.
    /// </summary>
    public int StatusCode { get; } = statusCode;

    /// <summary>
    /// The response body, if available.
    /// </summary>
    public string? ResponseBody { get; } = responseBody;
}

/// <summary>
/// Thrown when authentication fails or auth state is invalid.
/// </summary>
public class AuthenticationException(string reason, string? username = null, Exception? innerException = null)
    : TestFrameworkException(
        $"Authentication failed{(username is not null ? $" for '{username}'" : "")}: {reason}",
        innerException)
{
    /// <summary>
    /// The username that failed to authenticate.
    /// </summary>
    public string? Username { get; } = username;
}

/// <summary>
/// Thrown when test data setup or teardown fails.
/// </summary>
public class TestDataException(string operation, string? dataProfile = null, Exception? innerException = null)
    : TestFrameworkException(
        $"Test data {operation} failed{(dataProfile is not null ? $" for profile '{dataProfile}'" : "")}",
        innerException)
{
    /// <summary>
    /// The data operation that failed (seed, cleanup, load, etc.).
    /// </summary>
    public string Operation { get; } = operation;

    /// <summary>
    /// The data profile involved, if any.
    /// </summary>
    public string? DataProfile { get; } = dataProfile;
}

/// <summary>
/// Thrown when a database operation fails during testing.
/// </summary>
public class DatabaseTestException(string operation, string? query = null, Exception? innerException = null)
    : TestFrameworkException(
        $"Database operation failed: {operation}",
        innerException)
{
    /// <summary>
    /// The database operation that failed.
    /// </summary>
    public string Operation { get; } = operation;

    /// <summary>
    /// The SQL query that failed, if applicable.
    /// </summary>
    public string? Query { get; } = query;
}
