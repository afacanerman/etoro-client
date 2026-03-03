using EToro.Client.Models.Watchlists;

namespace EToro.Client.Services;

/// <summary>
/// Create, read, update, and delete watchlists and their items.
/// </summary>
public class WatchlistsService(EToroHttpClient http)
{
    // ── User Watchlists ───────────────────────────────────────────────────────

    /// <summary>Get all watchlists for the authenticated user.</summary>
    public Task<WatchlistsResponse> GetWatchlistsAsync(
        int? itemsPerPageForSingle = null,
        bool? ensureBuiltinWatchlists = null,
        bool? addRelatedAssets = null,
        CancellationToken ct = default)
    {
        var qs = QueryString.Build(
            ("itemsPerPageForSingle", itemsPerPageForSingle?.ToString()),
            ("ensureBuiltinWatchlists", ensureBuiltinWatchlists?.ToString()),
            ("addRelatedAssets", addRelatedAssets?.ToString()));
        return http.GetAsync<WatchlistsResponse>($"watchlists{qs}", ct);
    }

    /// <summary>Get a single watchlist by ID including its items.</summary>
    public Task<Watchlist> GetWatchlistAsync(
        long watchlistId,
        int? pageNumber = null,
        int? itemsPerPage = null,
        CancellationToken ct = default)
    {
        var qs = QueryString.Build(
            ("pageNumber", pageNumber?.ToString()),
            ("itemsPerPage", itemsPerPage?.ToString()));
        return http.GetAsync<Watchlist>($"watchlists/{watchlistId}{qs}", ct);
    }

    /// <summary>Create a new watchlist.</summary>
    public Task<Watchlist> CreateWatchlistAsync(
        string name,
        string? type = null,
        string? dynamicQuery = null,
        CancellationToken ct = default)
    {
        var qs = QueryString.Build(
            ("name", name),
            ("type", type),
            ("dynamicQuery", dynamicQuery));
        return http.PostAsync<Watchlist>($"watchlists{qs}", ct: ct);
    }

    /// <summary>Rename a watchlist.</summary>
    public Task RenameWatchlistAsync(
        long watchlistId, string newName, CancellationToken ct = default)
    {
        var qs = QueryString.Build(("newName", newName));
        return http.PutAsync($"watchlists/{watchlistId}{qs}", ct: ct);
    }

    /// <summary>Delete a watchlist.</summary>
    public Task DeleteWatchlistAsync(long watchlistId, CancellationToken ct = default)
        => http.DeleteAsync($"watchlists/{watchlistId}", ct: ct);

    // ── Watchlist Items ───────────────────────────────────────────────────────

    /// <summary>Add items to a watchlist.</summary>
    public Task AddItemsAsync(
        long watchlistId, IEnumerable<WatchlistItemDto> items, CancellationToken ct = default)
        => http.PostAsync($"watchlists/{watchlistId}/items", items, ct);

    /// <summary>Update (replace) items in a watchlist.</summary>
    public Task UpdateItemsAsync(
        long watchlistId, IEnumerable<WatchlistItemDto> items, CancellationToken ct = default)
        => http.PutAsync($"watchlists/{watchlistId}/items", items, ct);

    /// <summary>Remove items from a watchlist.</summary>
    public Task RemoveItemsAsync(
        long watchlistId, IEnumerable<WatchlistItemDto> items, CancellationToken ct = default)
        => http.DeleteAsync($"watchlists/{watchlistId}/items", items, ct);

    // ── Default Watchlists ────────────────────────────────────────────────────

    /// <summary>Add items to the default watchlist.</summary>
    public Task AddToDefaultWatchlistAsync(
        IEnumerable<WatchlistItemDto> items, CancellationToken ct = default)
        => http.PostAsync("watchlists/default-watchlist/selected-items", items, ct);

    /// <summary>Get items from all default watchlists.</summary>
    public Task<WatchlistsResponse> GetDefaultWatchlistItemsAsync(
        int? itemsLimit = null,
        int? itemsPerPage = null,
        CancellationToken ct = default)
    {
        var qs = QueryString.Build(
            ("itemsLimit", itemsLimit?.ToString()),
            ("itemsPerPage", itemsPerPage?.ToString()));
        return http.GetAsync<WatchlistsResponse>($"watchlists/default-watchlists/items{qs}", ct);
    }

    /// <summary>Create a new default watchlist.</summary>
    public Task<Watchlist> CreateDefaultWatchlistAsync(
        string name, string? type = null, string? dynamicQuery = null,
        CancellationToken ct = default)
    {
        var qs = QueryString.Build(
            ("name", name), ("type", type), ("dynamicQuery", dynamicQuery));
        return http.PostAsync<Watchlist>($"watchlists/newasdefault-watchlist{qs}", ct: ct);
    }

    /// <summary>Set a watchlist as the user's selected default.</summary>
    public Task SetUserDefaultWatchlistAsync(long watchlistId, CancellationToken ct = default)
        => http.PutAsync($"watchlists/setUserSelectedUserDefault/{watchlistId}", ct: ct);

    /// <summary>Update the rank of a watchlist.</summary>
    public Task RankWatchlistAsync(long watchlistId, int newRank, CancellationToken ct = default)
    {
        var qs = QueryString.Build(("newRank", newRank.ToString()));
        return http.PutAsync($"watchlists/rank/{watchlistId}{qs}", ct: ct);
    }

    // ── Public Watchlists ─────────────────────────────────────────────────────

    /// <summary>Get all public watchlists for a user.</summary>
    public Task<WatchlistsResponse> GetPublicWatchlistsAsync(
        long userId, CancellationToken ct = default)
        => http.GetAsync<WatchlistsResponse>($"watchlists/public/{userId}", ct);

    /// <summary>Get a specific public watchlist for a user.</summary>
    public Task<Watchlist> GetPublicWatchlistAsync(
        long userId, long watchlistId, CancellationToken ct = default)
        => http.GetAsync<Watchlist>($"watchlists/public/{userId}/{watchlistId}", ct);
}
