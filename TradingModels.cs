using System.Text.Json.Serialization;

namespace eToro.Client.Models.Trading;

// ── Open market order by amount ──────────────────────────────────────────────

public record MarketOpenByAmountRequest
{
    public required long InstrumentID { get; init; }
    public required bool IsBuy { get; init; }
    public required int Leverage { get; init; }
    public required decimal Amount { get; init; }
    public decimal? StopLossRate { get; init; }
    public decimal? TakeProfitRate { get; init; }
    public bool? IsTslEnabled { get; init; }
    public bool? IsNoStopLoss { get; init; }
    public bool? IsNoTakeProfit { get; init; }
}

// ── Open market order by units ────────────────────────────────────────────────

public record MarketOpenByUnitsRequest
{
    public required long InstrumentID { get; init; }
    public required bool IsBuy { get; init; }
    public required int Leverage { get; init; }
    public required decimal AmountInUnits { get; init; }
    public decimal? StopLossRate { get; init; }
    public decimal? TakeProfitRate { get; init; }
    public bool? IsTslEnabled { get; init; }
    public bool? IsNoStopLoss { get; init; }
    public bool? IsNoTakeProfit { get; init; }
}

// ── Market close order ────────────────────────────────────────────────────────

public record MarketCloseRequest
{
    public required long InstrumentId { get; init; }
    /// <summary>Units to partially close. Set to null for a full close.</summary>
    public decimal? UnitsToDeduct { get; init; }
}

// ── Limit order ───────────────────────────────────────────────────────────────

public record LimitOrderRequest
{
    public required long InstrumentID { get; init; }
    public required bool IsBuy { get; init; }
    public required int Leverage { get; init; }
    /// <summary>Target rate at which the order is triggered.</summary>
    public required decimal Rate { get; init; }
    /// <summary>Specify either Amount or AmountInUnits, not both.</summary>
    public decimal? Amount { get; init; }
    public decimal? AmountInUnits { get; init; }
    public decimal? StopLossRate { get; init; }
    public decimal? TakeProfitRate { get; init; }
    public bool? IsTslEnabled { get; init; }
    public bool? IsNoStopLoss { get; init; }
    public bool? IsNoTakeProfit { get; init; }
}

// ── Execution responses ───────────────────────────────────────────────────────

public record OrderExecutionResponse
{
    public long? OrderId { get; init; }
    public long? PositionId { get; init; }
    public long? InstrumentId { get; init; }
    public bool? IsBuy { get; init; }
    public decimal? OpenRate { get; init; }
    public decimal? Amount { get; init; }
    public DateTime? OpenDateTime { get; init; }
    public string? Status { get; init; }
}

// ── Portfolio & PnL ───────────────────────────────────────────────────────────

public record Position
{
    public long PositionId { get; init; }
    public long? OrderId { get; init; }
    public long InstrumentId { get; init; }
    public bool IsBuy { get; init; }
    public int Leverage { get; init; }
    public decimal OpenRate { get; init; }
    public decimal Amount { get; init; }
    public decimal? CurrentRate { get; init; }
    public decimal? NetProfit { get; init; }
    public DateTime? OpenDateTime { get; init; }
}

public record PortfolioResponse
{
    public List<Position> Positions { get; init; } = new();
    public decimal? TotalInvestedAmount { get; init; }
    public decimal? TotalNetProfit { get; init; }
}

public record PnlResponse
{
    public decimal? TotalGain { get; init; }
    public decimal? TotalInvestedAmount { get; init; }
    public decimal? Equity { get; init; }
    public decimal? AvailableCash { get; init; }
}

// ── Trade history ─────────────────────────────────────────────────────────────

public record TradeHistoryEntry
{
    public long? PositionId { get; init; }
    public long? OrderId { get; init; }
    public long? InstrumentId { get; init; }
    public bool? IsBuy { get; init; }
    public decimal? OpenRate { get; init; }
    public decimal? CloseRate { get; init; }
    public decimal? Amount { get; init; }
    public decimal? NetProfit { get; init; }
    public DateTime? OpenDateTime { get; init; }
    public DateTime? CloseDateTime { get; init; }
}

public record TradeHistoryResponse
{
    public List<TradeHistoryEntry> History { get; init; } = new();
    public int? TotalCount { get; init; }
}
