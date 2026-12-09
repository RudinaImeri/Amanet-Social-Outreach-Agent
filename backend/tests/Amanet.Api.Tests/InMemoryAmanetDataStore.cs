using System.Collections.Concurrent;
using Amanet.Application.Abstractions.Persistence;
using Amanet.Domain.LifeEvents;
using Amanet.Domain.Outreach;
using Amanet.Domain.Search;
using Amanet.Domain.SocialPosts;

namespace Amanet.Api.Tests;

internal sealed class InMemoryAmanetDataStore : IAmanetDataStore
{
    private readonly ConcurrentDictionary<Guid, SearchQuery> _queries = new();
    private readonly ConcurrentDictionary<Guid, SocialPost> _posts = new();
    private readonly ConcurrentDictionary<Guid, LifeEventAnalysis> _analyses = new();
    private readonly ConcurrentDictionary<Guid, OutreachSuggestion> _suggestions = new();

    public void Seed(SearchQuery query) => _queries[query.Id] = query;

    public void Seed(SocialPost post) => _posts[post.Id] = post;

    public void Seed(LifeEventAnalysis analysis) => _analyses[analysis.Id] = analysis;

    public void Seed(OutreachSuggestion suggestion) => _suggestions[suggestion.Id] = suggestion;

    public Task AddSearchQueryAsync(SearchQuery query, CancellationToken cancellationToken)
    {
        _queries[query.Id] = query;
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<SearchQuery>> GetSearchQueriesAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<SearchQuery>>(_queries.Values.OrderByDescending(query => query.CreatedAtUtc).ToArray());

    public Task<SearchQuery?> GetSearchQueryAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_queries.GetValueOrDefault(id));

    public Task CompleteSearchAsync(
        SearchQuery query,
        IReadOnlyCollection<SocialPost> posts,
        CancellationToken cancellationToken)
    {
        _queries[query.Id] = query;
        foreach (var post in posts)
        {
            _posts[post.Id] = post;
        }

        return Task.CompletedTask;
    }

    public Task MarkSearchFailedAsync(SearchQuery query, CancellationToken cancellationToken)
    {
        _queries[query.Id] = query;
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<SocialPost>> GetSocialPostsAsync(Guid searchQueryId, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<SocialPost>>(
            _posts.Values.Where(post => post.SearchQueryId == searchQueryId).OrderByDescending(post => post.CollectedAtUtc).ToArray());

    public Task<SocialPost?> GetSocialPostAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_posts.GetValueOrDefault(id));

    public Task AddLifeEventAnalysisAsync(LifeEventAnalysis analysis, CancellationToken cancellationToken)
    {
        _analyses[analysis.Id] = analysis;
        return Task.CompletedTask;
    }

    public Task<LifeEventAnalysis?> GetLifeEventAnalysisAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_analyses.GetValueOrDefault(id));

    public Task AddOutreachSuggestionAsync(OutreachSuggestion suggestion, CancellationToken cancellationToken)
    {
        _suggestions[suggestion.Id] = suggestion;
        return Task.CompletedTask;
    }

    public Task<OutreachSuggestion?> GetOutreachSuggestionAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_suggestions.GetValueOrDefault(id));

    public Task<IReadOnlyList<OutreachSuggestion>> GetOutreachSuggestionsAsync(
        ReviewStatus? status,
        CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<OutreachSuggestion>>(
            _suggestions.Values
                .Where(suggestion => status is null || suggestion.Status == status)
                .OrderByDescending(suggestion => suggestion.CreatedAtUtc)
                .ToArray());

    public Task UpdateOutreachSuggestionAsync(OutreachSuggestion suggestion, CancellationToken cancellationToken)
    {
        _suggestions[suggestion.Id] = suggestion;
        return Task.CompletedTask;
    }
}
