namespace Amanet.Domain.LifeEvents;

public sealed class LifeEventAnalysis
{
    private LifeEventAnalysis()
    {
        Rationale = string.Empty;
        RelevantContext = string.Empty;
    }

    public LifeEventAnalysis(
        Guid socialPostId,
        LifeEventType lifeEventType,
        decimal confidence,
        string rationale,
        string relevantContext)
    {
        if (socialPostId == Guid.Empty)
        {
            throw new ArgumentException("A social post ID is required.", nameof(socialPostId));
        }

        if (!Enum.IsDefined(lifeEventType))
        {
            throw new ArgumentOutOfRangeException(nameof(lifeEventType), "The life event type is not recognized.");
        }

        if (confidence is < 0m or > 1m)
        {
            throw new ArgumentOutOfRangeException(nameof(confidence), "Confidence must be between 0 and 1.");
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(rationale);
        ArgumentException.ThrowIfNullOrWhiteSpace(relevantContext);

        if (rationale.Trim().Length > 4_000)
        {
            throw new ArgumentException("Rationale cannot exceed 4,000 characters.", nameof(rationale));
        }

        if (relevantContext.Trim().Length > 2_000)
        {
            throw new ArgumentException("Relevant context cannot exceed 2,000 characters.", nameof(relevantContext));
        }

        SocialPostId = socialPostId;
        LifeEventType = lifeEventType;
        Confidence = confidence;
        Rationale = rationale.Trim();
        RelevantContext = relevantContext.Trim();
        AnalyzedAtUtc = DateTimeOffset.UtcNow;
        Id = Guid.NewGuid();
    }

    public Guid Id
    {
        get; private set;
    }

    public Guid SocialPostId
    {
        get; private set;
    }

    public LifeEventType LifeEventType
    {
        get; private set;
    }

    public decimal Confidence
    {
        get; private set;
    }

    public string Rationale
    {
        get; private set;
    }

    public string RelevantContext
    {
        get; private set;
    }

    public DateTimeOffset AnalyzedAtUtc
    {
        get; private set;
    }
}
