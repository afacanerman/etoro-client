namespace eToro.Client.Exceptions;

/// <summary>
/// Thrown when the eToro API returns a non-success HTTP status code.
/// </summary>
public class EToroApiException : Exception
{
    /// <summary>HTTP status code returned by the API.</summary>
    public int StatusCode { get; }

    /// <summary>Raw response body from the API.</summary>
    public string ResponseBody { get; }

    public EToroApiException(int statusCode, string responseBody)
        : base($"eToro API error {statusCode}: {responseBody}")
    {
        StatusCode = statusCode;
        ResponseBody = responseBody;
    }
}
