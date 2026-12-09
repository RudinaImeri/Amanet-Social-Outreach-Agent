using Amanet.Application.Abstractions.Providers;
using Amanet.Application.Common;
using Amanet.Domain.SocialPosts;

namespace Amanet.Infrastructure.Providers;

internal sealed class LifeEventAnalyzerNotConfigured : ILifeEventAnalyzer
{
    public Task<LifeEventAnalysisDraft> AnalyzeAsync(SocialPost post, CancellationToken cancellationToken) =>
        Task.FromException<LifeEventAnalysisDraft>(
            new CapabilityNotConfiguredException("Life event analysis provider"));
}
