using Amanet.Application.Abstractions.Persistence;
using Amanet.Application.Abstractions.Providers;
using Amanet.Application.Common;
using Amanet.Domain.Search;

namespace Amanet.Application.SearchQueries;

public sealed class SearchQueryService(IAmanetDataStore dataStore, ISocialPostSearchProvider searchProvider)
{
    public async Task<SearchQuery> CreateAsync(string queryText, CancellationToken cancellationToken)
    {
        var query = new SearchQuery(queryText);
        await dataStore.AddSearchQueryAsync(query, cancellationToken);
        return query;
    }

    public Task<IReadOnlyList<SearchQuery>> ListAsync(CancellationToken cancellationToken) =>
        dataStore.GetSearchQueriesAsync(cancellationToken);

    public async Task<SearchQuery> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await dataStore.GetSearchQueryAsync(id, cancellationToken)
        ?? throw new EntityNotFoundException("Search query", id);

    public async Task<int> ExecuteAsync(Guid id, CancellationToken cancellationToken)
    {
        var query = await GetAsync(id, cancellationToken);
        if (query.Status != SearchQueryStatus.Pending)
        {
            throw new InvalidOperationException("Only a pending search query can be executed.");
        }

        IReadOnlyList<Amanet.Domain.SocialPosts.SocialPost> posts;
        try
        {
            posts = await searchProvider.SearchPublicPostsAsync(query, cancellationToken);
        }
        catch (CapabilityNotConfiguredException)
        {
            throw;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            query.MarkFailed();
            await dataStore.MarkSearchFailedAsync(query, cancellationToken);
            throw new ExternalProviderException("public social search", exception);
        }

        if (posts.Any(post => post.SearchQueryId != query.Id))
        {
            throw new InvalidOperationException("The search provider returned a post for a different query.");
        }

        query.MarkCompleted();
        await dataStore.CompleteSearchAsync(query, posts, cancellationToken);
        return posts.Count;
    }
}
