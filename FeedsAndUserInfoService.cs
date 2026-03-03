using EToro.Client.Models.Feeds;
using EToro.Client.Models.UserInfo;

namespace EToro.Client.Services;

/// <summary>Read and post to eToro social feeds.</summary>
public class FeedsService(EToroHttpClient http)
{
    public Task<FeedResponse> GetInstrumentFeedAsync(long marketId, long? requesterUserId = null, int? take = null, int? offset = null, CancellationToken ct = default)
    {
        var qs = QueryString.Build(("requesterUserId", requesterUserId?.ToString()), ("take", take?.ToString()), ("offset", offset?.ToString()));
        return http.GetAsync<FeedResponse>($"feeds/instrument/{marketId}{qs}", ct);
    }

    public Task<FeedResponse> GetUserFeedAsync(long userId, long? requesterUserId = null, int? take = null, int? offset = null, CancellationToken ct = default)
    {
        var qs = QueryString.Build(("requesterUserId", requesterUserId?.ToString()), ("take", take?.ToString()), ("offset", offset?.ToString()));
        return http.GetAsync<FeedResponse>($"feeds/user/{userId}{qs}", ct);
    }

    public Task<FeedPost> CreatePostAsync(CreatePostRequest request, CancellationToken ct = default)
        => http.PostAsync<FeedPost>("feeds/post", request, ct);
}

/// <summary>Access eToro user profiles, search people, gain history, and live portfolios.</summary>
public class UserInfoService(EToroHttpClient http)
{
    public Task<PeopleResponse> GetPeopleAsync(IEnumerable<string>? usernames = null, IEnumerable<long>? cidList = null, CancellationToken ct = default)
    {
        var qs = QueryString.Build(("usernames", usernames?.JoinComma()), ("cidList", cidList?.JoinComma()));
        return http.GetAsync<PeopleResponse>($"user-info/people{qs}", ct);
    }

    /// <param name="period">Required. E.g. "LastTwoYears".</param>
    public Task<PeopleResponse> SearchPeopleAsync(string period, int? page = null, int? pageSize = null, string? sort = null, bool? popularInvestor = null, decimal? gainMax = null, int? countryId = null, long? instrumentId = null, CancellationToken ct = default)
    {
        var qs = QueryString.Build(("period", period), ("page", page?.ToString()), ("pageSize", pageSize?.ToString()), ("sort", sort), ("popularInvestor", popularInvestor?.ToString()), ("gainMax", gainMax?.ToString()), ("countryId", countryId?.ToString()), ("instrumentId", instrumentId?.ToString()));
        return http.GetAsync<PeopleResponse>($"user-info/people/search{qs}", ct);
    }

    public Task<GainResponse> GetUserGainAsync(string username, CancellationToken ct = default)
        => http.GetAsync<GainResponse>($"user-info/people/{username}/gain", ct);

    /// <param name="type">"Daily" or "Period".</param>
    public Task<GainResponse> GetUserDailyGainAsync(string username, string minDate, string maxDate, string type, CancellationToken ct = default)
    {
        var qs = QueryString.Build(("minDate", minDate), ("maxDate", maxDate), ("type", type));
        return http.GetAsync<GainResponse>($"user-info/people/{username}/daily-gain{qs}", ct);
    }

    public Task<LivePortfolioResponse> GetUserLivePortfolioAsync(string username, CancellationToken ct = default)
        => http.GetAsync<LivePortfolioResponse>($"user-info/people/{username}/portfolio/live", ct);

    /// <param name="period">E.g. "LastTwoYears".</param>
    public Task<TradeInfo> GetUserTradeInfoAsync(string username, string period, CancellationToken ct = default)
    {
        var qs = QueryString.Build(("period", period));
        return http.GetAsync<TradeInfo>($"user-info/people/{username}/tradeinfo{qs}", ct);
    }
}

/// <summary>Access Popular Investor (PI) data.</summary>
public class PiDataService(EToroHttpClient http)
{
    public Task<PiCopiersResponse> GetCopiersAsync(CancellationToken ct = default)
        => http.GetAsync<PiCopiersResponse>("pi-data/copiers", ct);
}

/// <summary>Access curated lists and market recommendations.</summary>
public class CuratedListsService(EToroHttpClient http)
{
    public Task<CuratedListsResponse> GetCuratedListsAsync(CancellationToken ct = default)
        => http.GetAsync<CuratedListsResponse>("curated-lists", ct);

    public Task<List<MarketRecommendation>> GetMarketRecommendationsAsync(int itemsCount, CancellationToken ct = default)
        => http.GetAsync<List<MarketRecommendation>>($"market-recommendations/{itemsCount}", ct);
}
