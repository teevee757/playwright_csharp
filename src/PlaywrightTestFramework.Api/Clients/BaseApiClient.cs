// BaseApiClient.cs - Base API client using Playwright's APIRequestContext

using System.Text.Json;
using PlaywrightTestFramework.Core.Configuration;
using PlaywrightTestFramework.Core.Exceptions;

namespace PlaywrightTestFramework.Api.Clients;

/// <summary>
/// Base API client using Playwright's APIRequestContext for HTTP operations.
/// Supports authentication (Bearer, API keys, Basic Auth), JSON/XML serialization,
/// and detailed request/response logging.
/// </summary>
public abstract class BaseApiClient
{
    protected IAPIRequestContext Request { get; }
    protected ILogger Logger { get; }
    protected string BaseUrl { get; }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    /// <summary>
    /// Initializes a new instance of the <see cref="BaseApiClient"/> class.
    /// </summary>
    /// <param name="request">Playwright API request context.</param>
    /// <param name="configuration">Configuration for API settings.</param>
    /// <param name="logger">Logger instance.</param>
    protected BaseApiClient(IAPIRequestContext request, IConfiguration configuration, ILogger logger)
    {
        Request = request;
        Logger = logger;
        BaseUrl = configuration.GetSection("Api").Get<ApiOptions>()?.BaseUrl
            ?? throw new ConfigurationException("Api:BaseUrl is not configured");
    }

    #region HTTP Methods

    /// <summary>
    /// Sends a GET request and deserializes the response.
    /// </summary>
    protected async Task<T> GetAsync<T>(string endpoint, Dictionary<string, string>? headers = null)
    {
        var url = BuildUrl(endpoint);
        Logger.LogInformation("GET {Url}", url);

        var options = new APIRequestContextOptions();
        if (headers is not null)
        {
            options.Headers = headers;
        }

        var response = await Request.GetAsync(url, options);
        return await HandleResponse<T>(response, "GET", url);
    }

    /// <summary>
    /// Sends a GET request and returns the raw response.
    /// </summary>
    protected async Task<IAPIResponse> GetRawAsync(string endpoint, Dictionary<string, string>? headers = null)
    {
        var url = BuildUrl(endpoint);
        Logger.LogInformation("GET {Url}", url);

        var options = new APIRequestContextOptions();
        if (headers is not null)
        {
            options.Headers = headers;
        }

        return await Request.GetAsync(url, options);
    }

    /// <summary>
    /// Sends a POST request with a JSON body and deserializes the response.
    /// </summary>
    protected async Task<TResponse> PostAsync<TRequest, TResponse>(
        string endpoint,
        TRequest body,
        Dictionary<string, string>? headers = null)
    {
        var url = BuildUrl(endpoint);
        Logger.LogInformation("POST {Url}", url);

        var options = new APIRequestContextOptions
        {
            DataObject = body
        };
        if (headers is not null)
        {
            options.Headers = headers;
        }

        var response = await Request.PostAsync(url, options);
        return await HandleResponse<TResponse>(response, "POST", url);
    }

    /// <summary>
    /// Sends a POST request and returns the raw response.
    /// </summary>
    protected async Task<IAPIResponse> PostRawAsync<TRequest>(
        string endpoint,
        TRequest body,
        Dictionary<string, string>? headers = null)
    {
        var url = BuildUrl(endpoint);
        Logger.LogInformation("POST {Url}", url);

        var options = new APIRequestContextOptions
        {
            DataObject = body
        };
        if (headers is not null)
        {
            options.Headers = headers;
        }

        return await Request.PostAsync(url, options);
    }

    /// <summary>
    /// Sends a PUT request with a JSON body and deserializes the response.
    /// </summary>
    protected async Task<TResponse> PutAsync<TRequest, TResponse>(
        string endpoint,
        TRequest body,
        Dictionary<string, string>? headers = null)
    {
        var url = BuildUrl(endpoint);
        Logger.LogInformation("PUT {Url}", url);

        var options = new APIRequestContextOptions
        {
            DataObject = body
        };
        if (headers is not null)
        {
            options.Headers = headers;
        }

        var response = await Request.PutAsync(url, options);
        return await HandleResponse<TResponse>(response, "PUT", url);
    }

    /// <summary>
    /// Sends a PATCH request with a JSON body and deserializes the response.
    /// </summary>
    protected async Task<TResponse> PatchAsync<TRequest, TResponse>(
        string endpoint,
        TRequest body,
        Dictionary<string, string>? headers = null)
    {
        var url = BuildUrl(endpoint);
        Logger.LogInformation("PATCH {Url}", url);

        var options = new APIRequestContextOptions
        {
            DataObject = body
        };
        if (headers is not null)
        {
            options.Headers = headers;
        }

        var response = await Request.PatchAsync(url, options);
        return await HandleResponse<TResponse>(response, "PATCH", url);
    }

    /// <summary>
    /// Sends a DELETE request and returns the status code.
    /// </summary>
    protected async Task<int> DeleteAsync(string endpoint, Dictionary<string, string>? headers = null)
    {
        var url = BuildUrl(endpoint);
        Logger.LogInformation("DELETE {Url}", url);

        var options = new APIRequestContextOptions();
        if (headers is not null)
        {
            options.Headers = headers;
        }

        var response = await Request.DeleteAsync(url, options);

        Logger.LogInformation("DELETE {Url} → {Status}", url, response.Status);
        return response.Status;
    }

    #endregion

    #region Response Handling

    /// <summary>
    /// Handles the API response: logs, validates status, and deserializes.
    /// </summary>
    private async Task<T> HandleResponse<T>(IAPIResponse response, string method, string url)
    {
        var status = response.Status;
        Logger.LogInformation("{Method} {Url} → {Status}", method, url, status);

        if (!response.Ok)
        {
            var body = await response.TextAsync();
            Logger.LogError(
                "API error: {Method} {Url} returned {Status}. Body: {Body}",
                method, url, status, body);

            throw new ApiException(method, url, status, body);
        }

        var json = await response.TextAsync();

        try
        {
            return JsonSerializer.Deserialize<T>(json, JsonOptions)
                ?? throw new ApiException(method, url, status, "Response deserialized to null");
        }
        catch (JsonException ex)
        {
            Logger.LogError(ex, "Failed to deserialize response from {Method} {Url}", method, url);
            throw new ApiException(method, url, status, json, ex);
        }
    }

    #endregion

    #region Utilities

    /// <summary>
    /// Builds a full URL from a relative endpoint.
    /// </summary>
    private string BuildUrl(string endpoint)
    {
        if (endpoint.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            return endpoint;

        return $"{BaseUrl.TrimEnd('/')}/{endpoint.TrimStart('/')}";
    }

    /// <summary>
    /// Creates an authorization header for Bearer token auth.
    /// </summary>
    protected static Dictionary<string, string> BearerAuth(string token) =>
        new() { ["Authorization"] = $"Bearer {token}" };

    /// <summary>
    /// Creates an authorization header for API key auth.
    /// </summary>
    protected static Dictionary<string, string> ApiKeyAuth(string key, string headerName = "X-API-Key") =>
        new() { [headerName] = key };

    /// <summary>
    /// Creates an authorization header for Basic auth.
    /// </summary>
    protected static Dictionary<string, string> BasicAuth(string username, string password)
    {
        var encoded = Convert.ToBase64String(
            System.Text.Encoding.UTF8.GetBytes($"{username}:{password}"));
        return new() { ["Authorization"] = $"Basic {encoded}" };
    }

    #endregion
}
