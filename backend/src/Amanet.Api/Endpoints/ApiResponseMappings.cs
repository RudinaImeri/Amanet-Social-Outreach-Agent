using Amanet.Api.Contracts;
using Amanet.Domain.LifeEvents;
using Amanet.Domain.Outreach;
using Amanet.Domain.Search;
using Amanet.Domain.SocialPosts;

namespace Amanet.Api.Endpoints;

internal static class ApiResponseMappings
{
    public static SearchQueryResponse ToResponse(SearchQuery query) =>
        new(query.Id, query.QueryText, query.CreatedAtUtc, query.Status);

    public static SocialPostResponse ToResponse(SocialPost post) =>
        new(post.Id, post.SearchQueryId, post.Platform, post.PostText, post.SourceReference,
            post.PublishedAtUtc, post.CollectedAtUtc, post.IsSampleData);

    public static LifeEventAnalysisResponse ToResponse(LifeEventAnalysis analysis) =>
        new(analysis.Id, analysis.SocialPostId, analysis.LifeEventType, analysis.Confidence,
            analysis.Rationale, analysis.RelevantContext, analysis.AnalyzedAtUtc);

    public static OutreachSuggestionResponse ToResponse(OutreachSuggestion suggestion) =>
        new(suggestion.Id, suggestion.LifeEventAnalysisId, suggestion.SuggestedMessage, suggestion.Status,
            suggestion.ReviewedMessage, suggestion.CreatedAtUtc, suggestion.ReviewedAtUtc);
}
