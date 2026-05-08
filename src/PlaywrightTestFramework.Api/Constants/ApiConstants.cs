// ApiConstants.cs - API module-specific constants

namespace PlaywrightTestFramework.Api.Constants;

/// <summary>
/// Constants specific to API testing operations.
/// </summary>
public static class ApiConstants
{
    /// <summary>
    /// HTTP methods.
    /// </summary>
    public static class HttpMethods
    {
        /// <summary>
        /// GET HTTP method.
        /// </summary>
        public const string Get = "GET";

        /// <summary>
        /// POST HTTP method.
        /// </summary>
        public const string Post = "POST";

        /// <summary>
        /// PUT HTTP method.
        /// </summary>
        public const string Put = "PUT";

        /// <summary>
        /// PATCH HTTP method.
        /// </summary>
        public const string Patch = "PATCH";

        /// <summary>
        /// DELETE HTTP method.
        /// </summary>
        public const string Delete = "DELETE";

        /// <summary>
        /// HEAD HTTP method.
        /// </summary>
        public const string Head = "HEAD";

        /// <summary>
        /// OPTIONS HTTP method.
        /// </summary>
        public const string Options = "OPTIONS";
    }

    /// <summary>
    /// Common HTTP headers.
    /// </summary>
    public static class Headers
    {
        /// <summary>
        /// Content-Type header name.
        /// </summary>
        public const string ContentType = "Content-Type";

        /// <summary>
        /// Authorization header name.
        /// </summary>
        public const string Authorization = "Authorization";

        /// <summary>
        /// Accept header name.
        /// </summary>
        public const string Accept = "Accept";

        /// <summary>
        /// User-Agent header name.
        /// </summary>
        public const string UserAgent = "User-Agent";

        /// <summary>
        /// API Key header name.
        /// </summary>
        public const string ApiKey = "X-API-Key";

        /// <summary>
        /// Correlation ID header name.
        /// </summary>
        public const string CorrelationId = "X-Correlation-ID";
    }

    /// <summary>
    /// Common content types.
    /// </summary>
    public static class ContentTypes
    {
        /// <summary>
        /// JSON content type.
        /// </summary>
        public const string Json = "application/json";

        /// <summary>
        /// XML content type.
        /// </summary>
        public const string Xml = "application/xml";

        /// <summary>
        /// Form URL encoded content type.
        /// </summary>
        public const string FormUrlEncoded = "application/x-www-form-urlencoded";

        /// <summary>
        /// Multipart form data content type.
        /// </summary>
        public const string MultipartFormData = "multipart/form-data";

        /// <summary>
        /// Plain text content type.
        /// </summary>
        public const string PlainText = "text/plain";
    }

    /// <summary>
    /// HTTP status code ranges.
    /// </summary>
    public static class StatusCodes
    {
        /// <summary>
        /// Success status code range start (200).
        /// </summary>
        public const int SuccessRangeStart = 200;

        /// <summary>
        /// Success status code range end (299).
        /// </summary>
        public const int SuccessRangeEnd = 299;

        /// <summary>
        /// OK status code (200).
        /// </summary>
        public const int Ok = 200;

        /// <summary>
        /// Created status code (201).
        /// </summary>
        public const int Created = 201;

        /// <summary>
        /// No Content status code (204).
        /// </summary>
        public const int NoContent = 204;

        /// <summary>
        /// Bad Request status code (400).
        /// </summary>
        public const int BadRequest = 400;

        /// <summary>
        /// Unauthorized status code (401).
        /// </summary>
        public const int Unauthorized = 401;

        /// <summary>
        /// Forbidden status code (403).
        /// </summary>
        public const int Forbidden = 403;

        /// <summary>
        /// Not Found status code (404).
        /// </summary>
        public const int NotFound = 404;

        /// <summary>
        /// Internal Server Error status code (500).
        /// </summary>
        public const int InternalServerError = 500;
    }

    /// <summary>
    /// API endpoint paths.
    /// </summary>
    public static class Endpoints
    {
        /// <summary>
        /// Health check endpoint path.
        /// </summary>
        public const string Health = "/health";

        /// <summary>
        /// API version endpoint path.
        /// </summary>
        public const string Version = "/version";

        /// <summary>
        /// Authentication endpoint path.
        /// </summary>
        public const string Auth = "/auth";

        /// <summary>
        /// Token endpoint path.
        /// </summary>
        public const string Token = "/token";
    }

    /// <summary>
    /// Request timeout values in milliseconds.
    /// </summary>
    public static class Timeouts
    {
        /// <summary>
        /// Default API request timeout (30 seconds).
        /// </summary>
        public const int DefaultRequestMs = 30_000;

        /// <summary>
        /// Short API request timeout (5 seconds).
        /// </summary>
        public const int ShortRequestMs = 5_000;

        /// <summary>
        /// Long API request timeout (60 seconds).
        /// </summary>
        public const int LongRequestMs = 60_000;
    }
}
