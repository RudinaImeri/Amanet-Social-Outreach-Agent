using Amanet.Domain.Search;
using Amanet.Domain.SocialPosts;

namespace Amanet.Application.Abstractions.Providers;

public interface ISocialPostSearchProvider
{
    Task<IReadOnlyList<SocialPost>> SearchPublicPostsAsync(
        SearchQuery query,
        CancellationToken cancellationToken);
}
