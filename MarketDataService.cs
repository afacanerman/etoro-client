using EToro.Client.Models.MarketData;

namespace EToro.Client.Services;

/// <summary>
/// Access real-time and historical market data including instruments, prices, and candles.
/// </summary>
public class MarketDataService(EToroHttpClient http)
{
    /// <summary>
    /// Search for instruments by symbol, name, or other fields.
    /// </summary>
    /// <param name="fields">Comma-separated list of fields to return (required). E.g. "instrumentId,internalSymbolFull,displayname"</param>
    /// <param name="searchText">Optional free-text search.</param>
    /// <param name="internalSymbolFull">Optional exact symbol filter (e.g. "BTC").</param>
    /// <param name="pageSize">Results per page.</param>
    /// <param name="pageNumber">1-based page number.</param>
    public Task<InstrumentSearchResponse> SearchInstrumentsAsync(
        string fields,
        string? searchText = null,
        string? internalSymbolFull = null,
        int? pageSize = null,
        int? pageNumber = null,
        CancellationToken ct = default)
    {
        var qs = QueryString.Build(
            ("fields", fields),
            ("searchText", searchText),
            ("internalSymbolFull", internalSymbolFull),
            ("pageSize", pageSize?.ToString()),
            ("pageNumber", pageNumber?.ToString()));
        return http.GetAsync<InstrumentSearchResponse>($"market-data/search{qs}", ct);
    }

    /// <summary>
    /// Get instrument metadata by IDs, exchange, type, or industry.
    /// </summary>
    public Task<InstrumentsResponse> GetInstrumentsAsync(
        IEnumerable<long>? instrumentIds = null,
        IEnumerable<int>? exchangeIds = null,
        IEnumerable<int>? stocksIndustryIds = null,
        IEnumerable<int>? instrumentTypeIds = null,
        CancellationToken ct = default)
    {
        var qs = QueryString.Build(
            ("instrumentIds", instrumentIds?.JoinComma()),
            ("exchangeIds", exchangeIds?.JoinComma()),
            ("stocksIndustryIds", stocksIndustryIds?.JoinComma()),
            ("instrumentTypeIds", instrumentTypeIds?.JoinComma()));
        return http.GetAsync<InstrumentsResponse>($"market-data/instruments{qs}", ct);
    }

    /// <summary>
    /// Get current buy/sell rates for the specified instruments.
    /// </summary>
    public Task<InstrumentRatesResponse> GetRatesAsync(
        IEnumerable<long> instrumentIds,
        CancellationToken ct = default)
    {
        var qs = QueryString.Build(("instrumentIds", instrumentIds.JoinComma()));
        return http.GetAsync<InstrumentRatesResponse>($"market-data/instruments/rates{qs}", ct);
    }

    /// <summary>
    /// Get historical closing prices for all instruments (bulk endpoint).
    /// </summary>
    public Task<object> GetHistoricalClosingPricesAsync(CancellationToken ct = default)
        => http.GetAsync<object>("market-data/instruments/history/closing-price", ct);

    /// <summary>
    /// Get OHLCV candles for an instrument.
    /// </summary>
    /// <param name="instrumentId">Instrument to fetch candles for.</param>
    /// <param name="direction">"asc" or "desc".</param>
    /// <param name="interval">Candle interval (e.g. "Day", "Hour").</param>
    /// <param name="candlesCount">Number of candles (max 1000).</param>
    public Task<CandlesResponse> GetCandlesAsync(
        long instrumentId,
        string direction,
        string interval,
        int candlesCount,
        CancellationToken ct = default)
        => http.GetAsync<CandlesResponse>(
            $"market-data/instruments/{instrumentId}/history/candles/{direction}/{interval}/{candlesCount}", ct);

    /// <summary>Get available exchanges.</summary>
    public Task<ExchangesResponse> GetExchangesAsync(
        IEnumerable<int>? exchangeIds = null,
        CancellationToken ct = default)
    {
        var qs = QueryString.Build(("exchangeIds", exchangeIds?.JoinComma()));
        return http.GetAsync<ExchangesResponse>($"market-data/exchanges{qs}", ct);
    }

    /// <summary>Get all instrument types.</summary>
    public Task<InstrumentTypesResponse> GetInstrumentTypesAsync(CancellationToken ct = default)
        => http.GetAsync<InstrumentTypesResponse>("market-data/instrument-types", ct);

    /// <summary>Get all stocks industries.</summary>
    public Task<StocksIndustriesResponse> GetStocksIndustriesAsync(
        IEnumerable<int>? stocksIndustryIds = null,
        CancellationToken ct = default)
    {
        var qs = QueryString.Build(("stocksIndustryIds", stocksIndustryIds?.JoinComma()));
        return http.GetAsync<StocksIndustriesResponse>($"market-data/stocks-industries{qs}", ct);
    }
}
