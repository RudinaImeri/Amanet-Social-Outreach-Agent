using Amanet.Domain.LifeEvents;
using Amanet.Domain.Outreach;
using Amanet.Domain.Search;
using Amanet.Domain.SocialPosts;

namespace Amanet.Application.Abstractions.Persistence;

public interface IAmanetDataStore
{
    Task AddSearchQueryAsync(SearchQuery query, CancellationToken cancellationToken);

    Task<IReadOnlyList<SearchQuery>> GetSearchQueriesAsync(CancellationToken cancellationToken);

    Task<SearchQuery?> GetSearchQueryAsync(Guid id, CancellationToken cancellationToken);

    Task CompleteSearchAsync(SearchQuery query, IReadOnlyCollection<SocialPost> posts, CancellationToken cancellationToken);

    Task MarkSearchFailedAsync(SearchQuery query, CancellationToken cancellationToken);

    Task<IReadOnlyList<SocialPost>> GetSocialPostsAsync(Guid searchQueryId, CancellationToken cancellationToken);

    Task<SocialPost?> GetSocialPostAsync(Guid id, CancellationToken cancellationToken);

    Task AddLifeEventAnalysisAsync(LifeEventAnalysis analysis, CancellationToken cancellationToken);

    Task<LifeEventAnalysis?> GetLifeEventAnalysisAsync(Guid id, CancellationToken cancellationToken);

    Task AddOutreachSuggestionAsync(OutreachSuggestion suggestion, CancellationToken cancellationToken);

    Task<OutreachSuggestion?> GetOutreachSuggestionAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<OutreachSuggestion>> GetOutreachSuggestionsAsync(
        ReviewStatus? status,
        CancellationToken cancellationToken);

    Task UpdateOutreachSuggestionAsync(OutreachSuggestion suggestion, CancellationToken cancellationToken);
}
