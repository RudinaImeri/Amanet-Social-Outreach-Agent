using Amanet.Application.Abstractions.Providers;
using Amanet.Application.Common;
using Amanet.Domain.Search;
using Amanet.Domain.SocialPosts;

namespace Amanet.Infrastructure.Providers;

internal sealed class SocialPostSearchProviderNotConfigured : ISocialPostSearchProvider
{
    public Task<IReadOnlyList<SocialPost>> SearchPublicPostsAsync(
        SearchQuery query,
        CancellationToken cancellationToken) =>
        Task.FromException<IReadOnlyList<SocialPost>>(
            new CapabilityNotConfiguredException("Public social media search"));
}
