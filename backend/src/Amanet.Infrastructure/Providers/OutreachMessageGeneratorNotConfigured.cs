using Amanet.Application.Abstractions.Providers;
using Amanet.Application.Common;
using Amanet.Domain.LifeEvents;
using Amanet.Domain.SocialPosts;

namespace Amanet.Infrastructure.Providers;

internal sealed class OutreachMessageGeneratorNotConfigured : IOutreachMessageGenerator
{
    public Task<string> GenerateDraftAsync(
        SocialPost post,
        LifeEventAnalysis analysis,
        CancellationToken cancellationToken) =>
        Task.FromException<string>(
            new CapabilityNotConfiguredException("Outreach message generation provider"));
}
