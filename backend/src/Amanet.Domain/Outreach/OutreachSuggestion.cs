namespace Amanet.Domain.Outreach;

public sealed class OutreachSuggestion
{
    private OutreachSuggestion()
    {
        SuggestedMessage = string.Empty;
    }

    public OutreachSuggestion(Guid lifeEventAnalysisId, string suggestedMessage)
    {
        if (lifeEventAnalysisId == Guid.Empty)
        {
            throw new ArgumentException("A life event analysis ID is required.", nameof(lifeEventAnalysisId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(suggestedMessage);

        LifeEventAnalysisId = lifeEventAnalysisId;
        SuggestedMessage = suggestedMessage.Trim();
        Status = ReviewStatus.PendingReview;
        CreatedAtUtc = DateTimeOffset.UtcNow;
        Id = Guid.NewGuid();
    }

    public Guid Id
    {
        get; private set;
    }

    public Guid LifeEventAnalysisId
    {
        get; private set;
    }

    public string SuggestedMessage
    {
        get; private set;
    }

    public ReviewStatus Status
    {
        get; private set;
    }

    public string? ReviewedMessage
    {
        get; private set;
    }

    public DateTimeOffset CreatedAtUtc
    {
        get; private set;
    }

    public DateTimeOffset? ReviewedAtUtc
    {
        get; private set;
    }

    public void Approve()
    {
        EnsurePendingReview();
        Status = ReviewStatus.Approved;
        ReviewedAtUtc = DateTimeOffset.UtcNow;
    }

    public void Edit(string reviewedMessage)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reviewedMessage);
        EnsurePendingReview();
        ReviewedMessage = reviewedMessage.Trim();
        Status = ReviewStatus.Edited;
        ReviewedAtUtc = DateTimeOffset.UtcNow;
    }

    public void Reject()
    {
        EnsurePendingReview();
        Status = ReviewStatus.Rejected;
        ReviewedAtUtc = DateTimeOffset.UtcNow;
    }

    private void EnsurePendingReview()
    {
        if (Status != ReviewStatus.PendingReview)
        {
            throw new InvalidOperationException("Only a suggestion pending review can be approved, edited, or rejected.");
        }
    }
}
