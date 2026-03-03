namespace EToro.Client.Models.MarketData;

public record InstrumentSearchResult
{
    public long? InstrumentId { get; init; }
    public long? InstrumentID { get; init; }
    public string? InternalSymbolFull { get; init; }
    public string? DisplayName { get; init; }
    public long? MarketId { get; init; }

    /// <summary>Returns whichever ID field is populated.</summary>
    public long ResolvedInstrumentId => InstrumentId ?? InstrumentID
        ?? throw new InvalidOperationException("No instrumentId in response");
}

public record InstrumentSearchResponse
{
    public List<InstrumentSearchResult> Instruments { get; init; } = new();
    public int? TotalCount { get; init; }
}

public record Instrument
{
    public long InstrumentId { get; init; }
    public string? DisplayName { get; init; }
    public string? InternalSymbolFull { get; init; }
    public int? InstrumentTypeId { get; init; }
    public int? ExchangeId { get; init; }
    public int? StocksIndustryId { get; init; }
}

public record InstrumentsResponse
{
    public List<Instrument> Instruments { get; init; } = new();
}

public record InstrumentRate
{
    public long InstrumentId { get; init; }
    public decimal? Buy { get; init; }
    public decimal? Sell { get; init; }
    public decimal? LastClose { get; init; }
    public DateTime? LastUpdate { get; init; }
}

public record InstrumentRatesResponse
{
    public List<InstrumentRate> Rates { get; init; } = new();
}

public record Candle
{
    public DateTime? Timestamp { get; init; }
    public decimal? Open { get; init; }
    public decimal? High { get; init; }
    public decimal? Low { get; init; }
    public decimal? Close { get; init; }
    public long? Volume { get; init; }
}

public record CandlesResponse
{
    public List<Candle> Candles { get; init; } = new();
}

public record Exchange
{
    public int ExchangeId { get; init; }
    public string? Name { get; init; }
    public string? Code { get; init; }
}

public record ExchangesResponse
{
    public List<Exchange> Exchanges { get; init; } = new();
}

public record InstrumentType
{
    public int InstrumentTypeId { get; init; }
    public string? Name { get; init; }
}

public record InstrumentTypesResponse
{
    public List<InstrumentType> InstrumentTypes { get; init; } = new();
}

public record StocksIndustry
{
    public int StocksIndustryId { get; init; }
    public string? Name { get; init; }
}

public record StocksIndustriesResponse
{
    public List<StocksIndustry> StocksIndustries { get; init; } = new();
}
