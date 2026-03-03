using eToro.Client.Models.Trading;

namespace eToro.Client.Services;

/// <summary>
/// Execute and manage market orders, limit orders, and view portfolio/PnL.
/// Provides separate methods for demo and real environments.
/// </summary>
public class TradingService(EToroHttpClient http)
{
    // ── Market Open Orders (by Amount) ────────────────────────────────────────

    /// <summary>Place a demo market order specifying the dollar amount to invest.</summary>
    public Task<OrderExecutionResponse> OpenMarketOrderByAmountDemoAsync(
        MarketOpenByAmountRequest request, CancellationToken ct = default)
        => http.PostAsync<OrderExecutionResponse>(
            "trading/execution/demo/market-open-orders/by-amount", request, ct);

    /// <summary>Place a real market order specifying the dollar amount to invest.</summary>
    public Task<OrderExecutionResponse> OpenMarketOrderByAmountAsync(
        MarketOpenByAmountRequest request, CancellationToken ct = default)
        => http.PostAsync<OrderExecutionResponse>(
            "trading/execution/market-open-orders/by-amount", request, ct);

    // ── Market Open Orders (by Units) ─────────────────────────────────────────

    /// <summary>Place a demo market order specifying the number of units.</summary>
    public Task<OrderExecutionResponse> OpenMarketOrderByUnitsDemoAsync(
        MarketOpenByUnitsRequest request, CancellationToken ct = default)
        => http.PostAsync<OrderExecutionResponse>(
            "trading/execution/demo/market-open-orders/by-units", request, ct);

    /// <summary>Place a real market order specifying the number of units.</summary>
    public Task<OrderExecutionResponse> OpenMarketOrderByUnitsAsync(
        MarketOpenByUnitsRequest request, CancellationToken ct = default)
        => http.PostAsync<OrderExecutionResponse>(
            "trading/execution/market-open-orders/by-units", request, ct);

    // ── Cancel Market Open Orders ─────────────────────────────────────────────

    /// <summary>Cancel a pending demo market open order.</summary>
    public Task CancelMarketOpenOrderDemoAsync(long orderId, CancellationToken ct = default)
        => http.DeleteAsync($"trading/execution/demo/market-open-orders/{orderId}", ct: ct);

    /// <summary>Cancel a pending real market open order.</summary>
    public Task CancelMarketOpenOrderAsync(long orderId, CancellationToken ct = default)
        => http.DeleteAsync($"trading/execution/market-open-orders/{orderId}", ct: ct);

    // ── Market Close Orders ───────────────────────────────────────────────────

    /// <summary>
    /// Close (fully or partially) a demo position by positionId.
    /// Set <see cref="MarketCloseRequest.UnitsToDeduct"/> to null for a full close.
    /// </summary>
    public Task<OrderExecutionResponse> ClosePositionDemoAsync(
        long positionId, MarketCloseRequest request, CancellationToken ct = default)
        => http.PostAsync<OrderExecutionResponse>(
            $"trading/execution/demo/market-close-orders/positions/{positionId}", request, ct);

    /// <summary>
    /// Close (fully or partially) a real position by positionId.
    /// Set <see cref="MarketCloseRequest.UnitsToDeduct"/> to null for a full close.
    /// </summary>
    public Task<OrderExecutionResponse> ClosePositionAsync(
        long positionId, MarketCloseRequest request, CancellationToken ct = default)
        => http.PostAsync<OrderExecutionResponse>(
            $"trading/execution/market-close-orders/positions/{positionId}", request, ct);

    /// <summary>Cancel a pending demo market close order.</summary>
    public Task CancelMarketCloseOrderDemoAsync(long orderId, CancellationToken ct = default)
        => http.DeleteAsync($"trading/execution/demo/market-close-orders/{orderId}", ct: ct);

    /// <summary>Cancel a pending real market close order.</summary>
    public Task CancelMarketCloseOrderAsync(long orderId, CancellationToken ct = default)
        => http.DeleteAsync($"trading/execution/market-close-orders/{orderId}", ct: ct);

    // ── Limit (Market-if-Touched) Orders ──────────────────────────────────────

    /// <summary>Place a demo limit order.</summary>
    public Task<OrderExecutionResponse> PlaceLimitOrderDemoAsync(
        LimitOrderRequest request, CancellationToken ct = default)
        => http.PostAsync<OrderExecutionResponse>(
            "trading/execution/demo/limit-orders", request, ct);

    /// <summary>Place a real limit order.</summary>
    public Task<OrderExecutionResponse> PlaceLimitOrderAsync(
        LimitOrderRequest request, CancellationToken ct = default)
        => http.PostAsync<OrderExecutionResponse>(
            "trading/execution/limit-orders", request, ct);

    /// <summary>Cancel a pending demo limit order.</summary>
    public Task CancelLimitOrderDemoAsync(long orderId, CancellationToken ct = default)
        => http.DeleteAsync($"trading/execution/demo/limit-orders/{orderId}", ct: ct);

    /// <summary>Cancel a pending real limit order.</summary>
    public Task CancelLimitOrderAsync(long orderId, CancellationToken ct = default)
        => http.DeleteAsync($"trading/execution/limit-orders/{orderId}", ct: ct);

    // ── Portfolio ─────────────────────────────────────────────────────────────

    /// <summary>Get current demo portfolio positions.</summary>
    public Task<PortfolioResponse> GetDemoPortfolioAsync(CancellationToken ct = default)
        => http.GetAsync<PortfolioResponse>("trading/info/demo/portfolio", ct);

    /// <summary>Get current real portfolio positions.</summary>
    public Task<PortfolioResponse> GetRealPortfolioAsync(CancellationToken ct = default)
        => http.GetAsync<PortfolioResponse>("trading/info/portfolio", ct);

    // ── PnL ───────────────────────────────────────────────────────────────────

    /// <summary>Get demo account PnL and available cash.</summary>
    public Task<PnlResponse> GetDemoPnlAsync(CancellationToken ct = default)
        => http.GetAsync<PnlResponse>("trading/info/demo/pnl", ct);

    /// <summary>Get real account PnL and available cash.</summary>
    public Task<PnlResponse> GetRealPnlAsync(CancellationToken ct = default)
        => http.GetAsync<PnlResponse>("trading/info/real/pnl", ct);

    // ── Trade History ─────────────────────────────────────────────────────────

    /// <summary>
    /// Get closed trade history.
    /// </summary>
    /// <param name="minDate">Start date (YYYY-MM-DD), required.</param>
    /// <param name="page">Page number (1-based).</param>
    /// <param name="pageSize">Results per page.</param>
    public Task<TradeHistoryResponse> GetTradeHistoryAsync(
        string minDate,
        int? page = null,
        int? pageSize = null,
        CancellationToken ct = default)
    {
        var qs = QueryString.Build(
            ("minDate", minDate),
            ("page", page?.ToString()),
            ("pageSize", pageSize?.ToString()));
        return http.GetAsync<TradeHistoryResponse>($"trading/info/trade/history{qs}", ct);
    }
}
