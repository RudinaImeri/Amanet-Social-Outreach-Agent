using Amanet.Domain.LifeEvents;
using Amanet.Domain.SocialPosts;

namespace Amanet.Application.Abstractions.Providers;

public interface ILifeEventAnalyzer
{
    Task<LifeEventAnalysisDraft> AnalyzeAsync(SocialPost post, CancellationToken cancellationToken);
}

public sealed record LifeEventAnalysisDraft(
    LifeEventType LifeEventType,
    decimal Confidence,
    string Rationale,
    string RelevantContext);
