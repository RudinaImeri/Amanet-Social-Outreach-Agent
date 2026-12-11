using System.ComponentModel.DataAnnotations;
using Amanet.Domain.LifeEvents;
using Amanet.Domain.Outreach;
using Amanet.Domain.Search;

namespace Amanet.Api.Contracts;

public sealed class CreateSearchQueryRequest
{
    [Required]
    [StringLength(500, MinimumLength = 1)]
    public string? QueryText
    {
        get; init;
    }
}

public sealed class EditOutreachSuggestionRequest
{
    [Required]
    [StringLength(5_000, MinimumLength = 1)]
    public string? Message
    {
        get; init;
    }
}

public sealed record SearchQueryResponse(Guid Id, string QueryText, DateTimeOffset CreatedAtUtc, SearchQueryStatus Status);

public sealed record SearchExecutionResponse(Guid QueryId, SearchQueryStatus Status, int PostsFound);

public sealed record SocialPostResponse(
    Guid Id,
    Guid SearchQueryId,
    string Platform,
    string PostText,
    string? SourceReference,
    DateTimeOffset? PublishedAtUtc,
    DateTimeOffset CollectedAtUtc,
    bool IsSampleData);

public sealed record LifeEventAnalysisResponse(
    Guid Id,
    Guid SocialPostId,
    LifeEventType LifeEventType,
    decimal Confidence,
    string Rationale,
    string RelevantContext,
    DateTimeOffset AnalyzedAtUtc);

public sealed record OutreachSuggestionResponse(
    Guid Id,
    Guid LifeEventAnalysisId,
    string SuggestedMessage,
    ReviewStatus Status,
    string? ReviewedMessage,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? ReviewedAtUtc);
