using System.Text.Json;
using System.Text.Json.Serialization;
using eToro.Client.Exceptions;

namespace eToro.Client;

/// <summary>
/// Base HTTP client that injects eToro authentication headers on every request.
/// </summary>
internal class EToroHttpClient
{
    private readonly HttpClient _http;

    internal static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    public EToroHttpClient(HttpClient http, EToroClientOptions options)
    {
        _http = http;
        _http.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
        _http.DefaultRequestHeaders.Add("x-api-key", options.ApiKey);
        _http.DefaultRequestHeaders.Add("x-user-key", options.UserKey);
    }

    public async Task<T> GetAsync<T>(string path, CancellationToken ct = default)
    {
        using var request = BuildRequest(HttpMethod.Get, path);
        return await SendAsync<T>(request, ct);
    }

    public async Task<T> PostAsync<T>(string path, object? body = null, CancellationToken ct = default)
    {
        using var request = BuildRequest(HttpMethod.Post, path, body);
        return await SendAsync<T>(request, ct);
    }

    public async Task PostAsync(string path, object? body = null, CancellationToken ct = default)
    {
        using var request = BuildRequest(HttpMethod.Post, path, body);
        await SendAsync(request, ct);
    }

    public async Task<T> PutAsync<T>(string path, object? body = null, CancellationToken ct = default)
    {
        using var request = BuildRequest(HttpMethod.Put, path, body);
        return await SendAsync<T>(request, ct);
    }

    public async Task PutAsync(string path, object? body = null, CancellationToken ct = default)
    {
        using var request = BuildRequest(HttpMethod.Put, path, body);
        await SendAsync(request, ct);
    }

    public async Task DeleteAsync(string path, object? body = null, CancellationToken ct = default)
    {
        using var request = BuildRequest(HttpMethod.Delete, path, body);
        await SendAsync(request, ct);
    }

    // -------------------------------------------------------------------------

    private static HttpRequestMessage BuildRequest(HttpMethod method, string path, object? body = null)
    {
        var request = new HttpRequestMessage(method, path);
        request.Headers.Add("x-request-id", Guid.NewGuid().ToString());
        if (body is not null)
        {
            request.Content = new StringContent(
                JsonSerializer.Serialize(body, JsonOptions),
                System.Text.Encoding.UTF8,
                "application/json");
        }
        return request;
    }

    private async Task<T> SendAsync<T>(HttpRequestMessage request, CancellationToken ct)
    {
        var response = await _http.SendAsync(request, ct);
        var json = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
            throw new EToroApiException((int)response.StatusCode, json);
        return JsonSerializer.Deserialize<T>(json, JsonOptions)
               ?? throw new EToroApiException(0, "Empty response body");
    }

    private async Task SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var response = await _http.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new EToroApiException((int)response.StatusCode, body);
        }
    }
}
