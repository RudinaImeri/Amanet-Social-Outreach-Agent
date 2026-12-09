using Amanet.Application.Abstractions.Persistence;
using Amanet.Application.Abstractions.Providers;
using Amanet.Application.Common;
using Amanet.Domain.LifeEvents;
using Amanet.Domain.Outreach;

namespace Amanet.Application.Outreach;

public sealed class OutreachSuggestionService(
    IAmanetDataStore dataStore,
    IOutreachMessageGenerator messageGenerator)
{
    public async Task<OutreachSuggestion> GenerateAsync(Guid analysisId, CancellationToken cancellationToken)
    {
        var analysis = await dataStore.GetLifeEventAnalysisAsync(analysisId, cancellationToken)
            ?? throw new EntityNotFoundException("Life event analysis", analysisId);
        var post = await dataStore.GetSocialPostAsync(analysis.SocialPostId, cancellationToken)
            ?? throw new EntityNotFoundException("Social post", analysis.SocialPostId);

        string message;
        try
        {
            message = await messageGenerator.GenerateDraftAsync(post, analysis, cancellationToken);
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
            throw new ExternalProviderException("outreach generation", exception);
        }

        var suggestion = new OutreachSuggestion(analysis.Id, message);
        await dataStore.AddOutreachSuggestionAsync(suggestion, cancellationToken);
        return suggestion;
    }

    public Task<IReadOnlyList<OutreachSuggestion>> ListAsync(
        ReviewStatus? status,
        CancellationToken cancellationToken) =>
        dataStore.GetOutreachSuggestionsAsync(status, cancellationToken);

    public async Task<OutreachSuggestion> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await dataStore.GetOutreachSuggestionAsync(id, cancellationToken)
        ?? throw new EntityNotFoundException("Outreach suggestion", id);

    public Task<OutreachSuggestion> ApproveAsync(Guid id, CancellationToken cancellationToken) =>
        ReviewAsync(id, suggestion => suggestion.Approve(), cancellationToken);

    public Task<OutreachSuggestion> EditAsync(Guid id, string message, CancellationToken cancellationToken) =>
        ReviewAsync(id, suggestion => suggestion.Edit(message), cancellationToken);

    public Task<OutreachSuggestion> RejectAsync(Guid id, CancellationToken cancellationToken) =>
        ReviewAsync(id, suggestion => suggestion.Reject(), cancellationToken);

    private async Task<OutreachSuggestion> ReviewAsync(
        Guid id,
        Action<OutreachSuggestion> decision,
        CancellationToken cancellationToken)
    {
        var suggestion = await GetAsync(id, cancellationToken);
        decision(suggestion);
        await dataStore.UpdateOutreachSuggestionAsync(suggestion, cancellationToken);
        return suggestion;
    }
}
