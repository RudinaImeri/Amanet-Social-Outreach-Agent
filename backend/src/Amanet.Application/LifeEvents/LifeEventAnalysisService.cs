using Amanet.Application.Abstractions.Persistence;
using Amanet.Application.Abstractions.Providers;
using Amanet.Application.Common;
using Amanet.Domain.LifeEvents;

namespace Amanet.Application.LifeEvents;

public sealed class LifeEventAnalysisService(IAmanetDataStore dataStore, ILifeEventAnalyzer analyzer)
{
    public async Task<LifeEventAnalysis> AnalyzePostAsync(Guid postId, CancellationToken cancellationToken)
    {
        var post = await dataStore.GetSocialPostAsync(postId, cancellationToken)
            ?? throw new EntityNotFoundException("Social post", postId);

        LifeEventAnalysisDraft draft;
        try
        {
            draft = await analyzer.AnalyzeAsync(post, cancellationToken);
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
            throw new ExternalProviderException("life event analysis", exception);
        }

        var analysis = new LifeEventAnalysis(
            post.Id,
            draft.LifeEventType,
            draft.Confidence,
            draft.Rationale,
            draft.RelevantContext);
        await dataStore.AddLifeEventAnalysisAsync(analysis, cancellationToken);
        return analysis;
    }

    public async Task<LifeEventAnalysis> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await dataStore.GetLifeEventAnalysisAsync(id, cancellationToken)
        ?? throw new EntityNotFoundException("Life event analysis", id);
}
