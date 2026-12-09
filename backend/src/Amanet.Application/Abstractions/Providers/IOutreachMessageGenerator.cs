using Amanet.Domain.LifeEvents;
using Amanet.Domain.SocialPosts;

namespace Amanet.Application.Abstractions.Providers;

public interface IOutreachMessageGenerator
{
    Task<string> GenerateDraftAsync(
        SocialPost post,
        LifeEventAnalysis analysis,
        CancellationToken cancellationToken);
}
