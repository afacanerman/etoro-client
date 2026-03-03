namespace EToro.Client;

/// <summary>
/// Utility for building URL query strings from key/value pairs.
/// </summary>
internal static class QueryString
{
    /// <summary>
    /// Builds a query string from a set of (key, value) tuples.
    /// Null or empty values are omitted. Returns "" if no params, otherwise "?k=v&amp;...".
    /// </summary>
    public static string Build(params (string Key, string? Value)[] parameters)
    {
        var parts = parameters
            .Where(p => !string.IsNullOrWhiteSpace(p.Value))
            .Select(p => $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value!)}");
        var joined = string.Join("&", parts);
        return string.IsNullOrEmpty(joined) ? "" : $"?{joined}";
    }
}

/// <summary>
/// Extension helpers used internally by the service layer.
/// </summary>
internal static class EnumerableExtensions
{
    /// <summary>Joins elements as a comma-separated string.</summary>
    public static string JoinComma<T>(this IEnumerable<T> source)
        => string.Join(",", source);
}
