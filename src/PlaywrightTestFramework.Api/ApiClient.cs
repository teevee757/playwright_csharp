// ApiClient.cs - Example showing how to use constants from Core and Api modules

namespace PlaywrightTestFramework.Api;

/// <summary>
/// Example API client demonstrating constant usage.
/// </summary>
public class ApiClient
{
    private readonly ILogger<ApiClient> _logger;
    private readonly HttpClient _httpClient;

    public ApiClient(ILogger<ApiClient> logger, HttpClient httpClient)
    {
        _logger = logger;
        _httpClient = httpClient;

        // Using GlobalConstants from Core (available via GlobalUsings.cs)
        _httpClient.Timeout = TimeSpan.FromMilliseconds(GlobalConstants.Timeouts.DefaultMs);
    }

    /// <summary>
    /// Makes a GET request to the specified endpoint.
    /// </summary>
    public async Task<HttpResponseMessage> GetAsync(string endpoint)
    {
        // Using ApiConstants from this module (available via GlobalUsings.cs)
        _logger.LogInformation("Making {Method} request to {Endpoint}",
            ApiConstants.HttpMethods.Get,
            endpoint);

        var request = new HttpRequestMessage(HttpMethod.Get, endpoint);

        // Using ApiConstants for headers
        request.Headers.Add(ApiConstants.Headers.Accept, ApiConstants.ContentTypes.Json);

        var response = await _httpClient.SendAsync(request);

        // Using ApiConstants for status code checking
        if (response.StatusCode == (System.Net.HttpStatusCode)ApiConstants.StatusCodes.Ok)
        {
            _logger.LogInformation("Request successful");
        }

        return response;
    }

    /// <summary>
    /// Checks if the API is healthy.
    /// </summary>
    public async Task<bool> IsHealthyAsync()
    {
        // Using ApiConstants for endpoint path
        var response = await GetAsync(ApiConstants.Endpoints.Health);

        // Using ApiConstants for status code range checking
        var statusCode = (int)response.StatusCode;
        return statusCode >= ApiConstants.StatusCodes.SuccessRangeStart
            && statusCode <= ApiConstants.StatusCodes.SuccessRangeEnd;
    }
}
