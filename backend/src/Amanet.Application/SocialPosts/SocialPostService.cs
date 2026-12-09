using Amanet.Application.Abstractions.Persistence;
using Amanet.Application.Common;
using Amanet.Domain.SocialPosts;

namespace Amanet.Application.SocialPosts;

public sealed class SocialPostService(IAmanetDataStore dataStore)
{
    public async Task<IReadOnlyList<SocialPost>> ListForQueryAsync(Guid queryId, CancellationToken cancellationToken)
    {
        if (await dataStore.GetSearchQueryAsync(queryId, cancellationToken) is null)
        {
            throw new EntityNotFoundException("Search query", queryId);
        }

        return await dataStore.GetSocialPostsAsync(queryId, cancellationToken);
    }

    public async Task<SocialPost> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await dataStore.GetSocialPostAsync(id, cancellationToken)
        ?? throw new EntityNotFoundException("Social post", id);
}
