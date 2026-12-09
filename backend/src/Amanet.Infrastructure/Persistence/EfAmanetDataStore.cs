using Amanet.Application.Abstractions.Persistence;
using Amanet.Domain.LifeEvents;
using Amanet.Domain.Outreach;
using Amanet.Domain.Search;
using Amanet.Domain.SocialPosts;
using Microsoft.EntityFrameworkCore;

namespace Amanet.Infrastructure.Persistence;

internal sealed class EfAmanetDataStore(ApplicationDbContext dbContext) : IAmanetDataStore
{
    public async Task AddSearchQueryAsync(SearchQuery query, CancellationToken cancellationToken)
    {
        dbContext.SearchQueries.Add(query);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SearchQuery>> GetSearchQueriesAsync(CancellationToken cancellationToken) =>
        await dbContext.SearchQueries
            .AsNoTracking()
            .OrderByDescending(query => query.CreatedAtUtc)
            .ToListAsync(cancellationToken);

    public Task<SearchQuery?> GetSearchQueryAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.SearchQueries.FirstOrDefaultAsync(query => query.Id == id, cancellationToken);

    public async Task CompleteSearchAsync(
        SearchQuery query,
        IReadOnlyCollection<SocialPost> posts,
        CancellationToken cancellationToken)
    {
        dbContext.SearchQueries.Update(query);
        if (posts.Count > 0)
        {
            dbContext.SocialPosts.AddRange(posts);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task MarkSearchFailedAsync(SearchQuery query, CancellationToken cancellationToken)
    {
        dbContext.SearchQueries.Update(query);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SocialPost>> GetSocialPostsAsync(
        Guid searchQueryId,
        CancellationToken cancellationToken) =>
        await dbContext.SocialPosts
            .AsNoTracking()
            .Where(post => post.SearchQueryId == searchQueryId)
            .OrderByDescending(post => post.CollectedAtUtc)
            .ToListAsync(cancellationToken);

    public Task<SocialPost?> GetSocialPostAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.SocialPosts.AsNoTracking().FirstOrDefaultAsync(post => post.Id == id, cancellationToken);

    public async Task AddLifeEventAnalysisAsync(LifeEventAnalysis analysis, CancellationToken cancellationToken)
    {
        dbContext.LifeEventAnalyses.Add(analysis);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<LifeEventAnalysis?> GetLifeEventAnalysisAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.LifeEventAnalyses.AsNoTracking().FirstOrDefaultAsync(analysis => analysis.Id == id, cancellationToken);

    public async Task AddOutreachSuggestionAsync(OutreachSuggestion suggestion, CancellationToken cancellationToken)
    {
        dbContext.OutreachSuggestions.Add(suggestion);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<OutreachSuggestion?> GetOutreachSuggestionAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.OutreachSuggestions.FirstOrDefaultAsync(suggestion => suggestion.Id == id, cancellationToken);

    public async Task<IReadOnlyList<OutreachSuggestion>> GetOutreachSuggestionsAsync(
        ReviewStatus? status,
        CancellationToken cancellationToken)
    {
        var suggestions = dbContext.OutreachSuggestions.AsNoTracking();
        if (status is not null)
        {
            suggestions = suggestions.Where(suggestion => suggestion.Status == status.Value);
        }

        return await suggestions
            .OrderByDescending(suggestion => suggestion.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task UpdateOutreachSuggestionAsync(
        OutreachSuggestion suggestion,
        CancellationToken cancellationToken)
    {
        dbContext.OutreachSuggestions.Update(suggestion);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
