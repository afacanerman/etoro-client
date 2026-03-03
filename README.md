# eToro.Client

A strongly-typed .NET 8 client library for the [eToro Public API](https://api-portal.etoro.com/).

## Installation

Add the project reference or NuGet package:

```bash
dotnet add package eToro.Client
```

## Authentication

You need two keys from **eToro Settings → Trading → Create New Key**:

| Header | Description |
|---|---|
| `x-api-key` | Your Public API Key |
| `x-user-key` | Your User Key (tied to Demo or Real environment) |

## Quick Start

```csharp
using eToro.Client;

var client = EToroClient.Create(new EToroClientOptions
{
    ApiKey  = "YOUR_PUBLIC_API_KEY",
    UserKey = "YOUR_USER_KEY"
});

// 1. Resolve instrument ID for BTC
var search = await client.MarketData.SearchInstrumentsAsync(
    fields: "instrumentId,internalSymbolFull,displayname",
    internalSymbolFull: "BTC");

var btc = search.Instruments.First();
long instrumentId = btc.ResolvedInstrumentId;

// 2. Get current price
var rates = await client.MarketData.GetRatesAsync([instrumentId]);
Console.WriteLine($"BTC buy: {rates.Rates[0].Buy}");

// 3. Open a demo market order ($100 worth of BTC, 1x leverage)
var order = await client.Trading.OpenMarketOrderByAmountDemoAsync(new()
{
    InstrumentID = instrumentId,
    IsBuy        = true,
    Leverage     = 1,
    Amount       = 100m
});

Console.WriteLine($"Opened position: {order.PositionId}");

// 4. Close the position
await client.Trading.ClosePositionDemoAsync(order.PositionId!.Value, new()
{
    InstrumentId    = instrumentId,
    UnitsToDeduct   = null   // null = full close
});
```

## ASP.NET Core / Dependency Injection

```csharp
// Program.cs
builder.Services.AddEToroClient(new EToroClientOptions
{
    ApiKey  = builder.Configuration["EToro:ApiKey"]!,
    UserKey = builder.Configuration["EToro:UserKey"]!
});

// Your service
public class MyTradingService(EToroClient client)
{
    public async Task<decimal?> GetBtcPriceAsync()
    {
        var result = await client.MarketData.SearchInstrumentsAsync(
            fields: "instrumentId", internalSymbolFull: "BTC");
        var id = result.Instruments.First().ResolvedInstrumentId;
        var rates = await client.MarketData.GetRatesAsync([id]);
        return rates.Rates.FirstOrDefault()?.Buy;
    }
}
```

## Services

### `client.MarketData`

| Method | Endpoint |
|---|---|
| `SearchInstrumentsAsync(fields, ...)` | `GET /market-data/search` |
| `GetInstrumentsAsync(...)` | `GET /market-data/instruments` |
| `GetRatesAsync(instrumentIds)` | `GET /market-data/instruments/rates` |
| `GetHistoricalClosingPricesAsync()` | `GET /market-data/instruments/history/closing-price` |
| `GetCandlesAsync(id, direction, interval, count)` | `GET /market-data/instruments/{id}/history/candles/...` |
| `GetExchangesAsync(...)` | `GET /market-data/exchanges` |
| `GetInstrumentTypesAsync()` | `GET /market-data/instrument-types` |
| `GetStocksIndustriesAsync(...)` | `GET /market-data/stocks-industries` |

### `client.Trading`

| Method | Endpoint |
|---|---|
| `OpenMarketOrderByAmountDemoAsync(req)` | `POST /trading/execution/demo/market-open-orders/by-amount` |
| `OpenMarketOrderByAmountAsync(req)` | `POST /trading/execution/market-open-orders/by-amount` |
| `OpenMarketOrderByUnitsDemoAsync(req)` | `POST /trading/execution/demo/market-open-orders/by-units` |
| `OpenMarketOrderByUnitsAsync(req)` | `POST /trading/execution/market-open-orders/by-units` |
| `CancelMarketOpenOrderDemoAsync(orderId)` | `DELETE /trading/execution/demo/market-open-orders/{id}` |
| `CancelMarketOpenOrderAsync(orderId)` | `DELETE /trading/execution/market-open-orders/{id}` |
| `ClosePositionDemoAsync(positionId, req)` | `POST /trading/execution/demo/market-close-orders/positions/{id}` |
| `ClosePositionAsync(positionId, req)` | `POST /trading/execution/market-close-orders/positions/{id}` |
| `CancelMarketCloseOrderDemoAsync(orderId)` | `DELETE /trading/execution/demo/market-close-orders/{id}` |
| `CancelMarketCloseOrderAsync(orderId)` | `DELETE /trading/execution/market-close-orders/{id}` |
| `PlaceLimitOrderDemoAsync(req)` | `POST /trading/execution/demo/limit-orders` |
| `PlaceLimitOrderAsync(req)` | `POST /trading/execution/limit-orders` |
| `CancelLimitOrderDemoAsync(orderId)` | `DELETE /trading/execution/demo/limit-orders/{id}` |
| `CancelLimitOrderAsync(orderId)` | `DELETE /trading/execution/limit-orders/{id}` |
| `GetDemoPortfolioAsync()` | `GET /trading/info/demo/portfolio` |
| `GetRealPortfolioAsync()` | `GET /trading/info/portfolio` |
| `GetDemoPnlAsync()` | `GET /trading/info/demo/pnl` |
| `GetRealPnlAsync()` | `GET /trading/info/real/pnl` |
| `GetTradeHistoryAsync(minDate, ...)` | `GET /trading/info/trade/history` |

### `client.Watchlists`

| Method | Endpoint |
|---|---|
| `GetWatchlistsAsync(...)` | `GET /watchlists` |
| `GetWatchlistAsync(id, ...)` | `GET /watchlists/{id}` |
| `CreateWatchlistAsync(name, ...)` | `POST /watchlists` |
| `RenameWatchlistAsync(id, name)` | `PUT /watchlists/{id}` |
| `DeleteWatchlistAsync(id)` | `DELETE /watchlists/{id}` |
| `AddItemsAsync(id, items)` | `POST /watchlists/{id}/items` |
| `UpdateItemsAsync(id, items)` | `PUT /watchlists/{id}/items` |
| `RemoveItemsAsync(id, items)` | `DELETE /watchlists/{id}/items` |
| `GetPublicWatchlistsAsync(userId)` | `GET /watchlists/public/{userId}` |
| `GetPublicWatchlistAsync(userId, id)` | `GET /watchlists/public/{userId}/{id}` |
| *(+ default watchlist methods)* | |

### `client.Feeds`

| Method | Endpoint |
|---|---|
| `GetInstrumentFeedAsync(marketId, ...)` | `GET /feeds/instrument/{marketId}` |
| `GetUserFeedAsync(userId, ...)` | `GET /feeds/user/{userId}` |
| `CreatePostAsync(req)` | `POST /feeds/post` |

### `client.UserInfo`

| Method | Endpoint |
|---|---|
| `GetPeopleAsync(usernames, cids)` | `GET /user-info/people` |
| `SearchPeopleAsync(period, ...)` | `GET /user-info/people/search` |
| `GetUserGainAsync(username)` | `GET /user-info/people/{username}/gain` |
| `GetUserDailyGainAsync(username, ...)` | `GET /user-info/people/{username}/daily-gain` |
| `GetUserLivePortfolioAsync(username)` | `GET /user-info/people/{username}/portfolio/live` |
| `GetUserTradeInfoAsync(username, period)` | `GET /user-info/people/{username}/tradeinfo` |

### `client.PiData`

| Method | Endpoint |
|---|---|
| `GetCopiersAsync()` | `GET /pi-data/copiers` |

### `client.CuratedLists`

| Method | Endpoint |
|---|---|
| `GetCuratedListsAsync()` | `GET /curated-lists` |
| `GetMarketRecommendationsAsync(count)` | `GET /market-recommendations/{count}` |

## Error Handling

All methods throw `EToroApiException` on non-2xx responses:

```csharp
try
{
    var order = await client.Trading.OpenMarketOrderByAmountAsync(req);
}
catch (EToroApiException ex)
{
    Console.WriteLine($"HTTP {ex.StatusCode}: {ex.ResponseBody}");
}
```

## Notes

- Use **Demo** methods (`*Demo*`) and a **Virtual/Demo** User Key for testing.
- Use **Real** methods and a **Real** User Key for live trading.
- Trading request bodies use **PascalCase** fields as required by the eToro API.
- `positionId` (not `orderId`) is required to close a position.
