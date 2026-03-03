namespace eToro.Client.Models.Watchlists;

public record Watchlist
{
    public long WatchlistId { get; init; }
    public string? Name { get; init; }
    public string? Type { get; init; }
    public bool? IsDefault { get; init; }
    public List<WatchlistItem>? Items { get; init; }
}

public record WatchlistItem
{
    public long ItemId { get; init; }
    public string? ItemType { get; init; }
    public int? ItemRank { get; init; }
}

public record WatchlistItemDto
{
    public required long ItemId { get; init; }
    /// <summary>"Instrument" or "Person"</summary>
    public required string ItemType { get; init; }
    public int? ItemRank { get; init; }
}

public record WatchlistsResponse
{
    public List<Watchlist> Watchlists { get; init; } = new();
}
