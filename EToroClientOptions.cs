namespace eToro.Client;

/// <summary>
/// Configuration options for the eToro API client.
/// </summary>
public class EToroClientOptions
{
    /// <summary>
    /// Your eToro Public API Key (x-api-key header).
    /// </summary>
    public required string ApiKey { get; set; }

    /// <summary>
    /// Your eToro User Key (x-user-key header).
    /// </summary>
    public required string UserKey { get; set; }

    /// <summary>
    /// Base URL for the eToro API. Defaults to the production endpoint.
    /// </summary>
    public string BaseUrl { get; set; } = "https://public-api.etoro.com/api/v1";
}
