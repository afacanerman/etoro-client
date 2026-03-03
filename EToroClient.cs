using EToro.Client.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EToro.Client;

/// <summary>
/// The main entry point for the EToro API client.
/// Provides access to all service areas: market data, trading, watchlists, feeds, and user info.
/// </summary>
public class EToroClient
{
    /// <summary>Market data: search instruments, get rates, candles, exchanges, and reference data.</summary>
    public MarketDataService MarketData { get; }

    /// <summary>Trading: open/close/cancel market and limit orders (demo and real). View portfolio and PnL.</summary>
    public TradingService Trading { get; }

    /// <summary>Watchlists: create, update, delete, and manage watchlist items.</summary>
    public WatchlistsService Watchlists { get; }

    /// <summary>Feeds: read instrument and user feeds, create posts.</summary>
    public FeedsService Feeds { get; }

    /// <summary>User info: search people, get gain history, live portfolios, and trade stats.</summary>
    public UserInfoService UserInfo { get; }

    /// <summary>Popular Investors: copier counts and PI data.</summary>
    public PiDataService PiData { get; }

    /// <summary>Curated lists and market recommendations.</summary>
    public CuratedListsService CuratedLists { get; }

    /// <summary>
    /// Create an <see cref="EToroClient"/> using an existing <see cref="HttpClient"/>.
    /// Useful when integrating with ASP.NET Core's IHttpClientFactory.
    /// </summary>
    public EToroClient(HttpClient httpClient, EToroClientOptions options)
    {
        var inner = new EToroHttpClient(httpClient, options);
        MarketData   = new MarketDataService(inner);
        Trading      = new TradingService(inner);
        Watchlists   = new WatchlistsService(inner);
        Feeds        = new FeedsService(inner);
        UserInfo     = new UserInfoService(inner);
        PiData       = new PiDataService(inner);
        CuratedLists = new CuratedListsService(inner);
    }

    /// <summary>
    /// Create a standalone <see cref="EToroClient"/> that manages its own <see cref="HttpClient"/>.
    /// Suitable for console apps or simple scripts.
    /// </summary>
    public static EToroClient Create(EToroClientOptions options)
    {
        var httpClient = new HttpClient();
        return new EToroClient(httpClient, options);
    }
}

/// <summary>
/// Extensions for registering the eToro client with Microsoft.Extensions.DependencyInjection.
/// </summary>
public static class EToroClientServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="EToroClient"/> as a singleton in the DI container,
    /// backed by a named <see cref="IHttpClientFactory"/> entry.
    /// </summary>
    /// <example>
    /// builder.Services.AddEToroClient(new EToroClientOptions
    /// {
    ///     ApiKey  = "your-api-key",
    ///     UserKey = "your-user-key"
    /// });
    /// </example>
    public static IServiceCollection AddEToroClient(
        this IServiceCollection services,
        EToroClientOptions options)
    {
        services.AddHttpClient<EToroClient>("etoro");
        services.AddSingleton(options);
        services.AddSingleton<EToroClient>(sp =>
        {
            var factory = sp.GetRequiredService<IHttpClientFactory>();
            var http = factory.CreateClient("etoro");
            return new EToroClient(http, options);
        });
        return services;
    }
}
