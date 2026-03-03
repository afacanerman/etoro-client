namespace EToro.Client.Models.Feeds
{
    public record FeedPost
    {
        public string? PostId { get; init; }
        public long? OwnerId { get; init; }
        public string? OwnerUsername { get; init; }
        public string? Message { get; init; }
        public DateTime? CreatedAt { get; init; }
        public int? LikesCount { get; init; }
        public int? CommentsCount { get; init; }
    }

    public record FeedResponse
    {
        public List<FeedPost> Posts { get; init; } = new();
        public int? TotalCount { get; init; }
    }

    public record CreatePostRequest
    {
        public required long Owner { get; init; }
        public required string Message { get; init; }
        public object? Tags { get; init; }
        public object? Mentions { get; init; }
        public List<object>? Attachments { get; init; }
    }
}

namespace EToro.Client.Models.UserInfo
{

    public record Person
    {
        public long? Cid { get; init; }
        public long? UserId { get; init; }
        public string? Username { get; init; }
        public string? FullName { get; init; }
        public bool? IsPopularInvestor { get; init; }
        public int? CopyCount { get; init; }
        public int? CountryId { get; init; }

        /// <summary>Returns the resolved numeric user ID.</summary>
        public long ResolvedUserId => Cid ?? UserId
            ?? throw new InvalidOperationException("No userId/CID in response");
    }

    public record PeopleResponse
    {
        public List<Person> People { get; init; } = new();
        public int? TotalCount { get; init; }
    }

    public record GainDataPoint
    {
        public DateTime? Date { get; init; }
        public decimal? Gain { get; init; }
    }

    public record GainResponse
    {
        public List<GainDataPoint> Data { get; init; } = new();
    }

    public record LivePortfolioPosition
    {
        public long? InstrumentId { get; init; }
        public string? Symbol { get; init; }
        public decimal? Value { get; init; }
        public decimal? Allocation { get; init; }
    }

    public record LivePortfolioResponse
    {
        public List<LivePortfolioPosition> Positions { get; init; } = new();
    }

    public record TradeInfo
    {
        public int? TradesCount { get; init; }
        public int? WinningTradesCount { get; init; }
        public decimal? WinRatio { get; init; }
        public decimal? AverageHoldTime { get; init; }
    }

    public record CuratedList
    {
        public long? ListId { get; init; }
        public string? Name { get; init; }
        public string? Description { get; init; }
    }

    public record CuratedListsResponse
    {
        public List<CuratedList> Lists { get; init; } = new();
    }

    public record MarketRecommendation
    {
        public long? InstrumentId { get; init; }
        public string? Symbol { get; init; }
        public string? Reason { get; init; }
    }

    public record PiCopier
    {
        public string? Username { get; init; }
        public long? Cid { get; init; }
        public int? CopyCount { get; init; }
        public decimal? Gain { get; init; }
    }

    public record PiCopiersResponse
    {
        public List<PiCopier> Copiers { get; init; } = new();
    }
}
