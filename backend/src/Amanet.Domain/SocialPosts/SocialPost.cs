namespace Amanet.Domain.SocialPosts;

public sealed class SocialPost
{
    private SocialPost()
    {
        Platform = string.Empty;
        PostText = string.Empty;
    }

    public SocialPost(
        Guid searchQueryId,
        string platform,
        string postText,
        string? sourceReference = null,
        DateTimeOffset? publishedAtUtc = null,
        bool isSampleData = false)
    {
        if (searchQueryId == Guid.Empty)
        {
            throw new ArgumentException("A search query ID is required.", nameof(searchQueryId));
        }

        SearchQueryId = searchQueryId;
        Platform = RequiredText(platform, nameof(platform));
        PostText = RequiredText(postText, nameof(postText));
        SourceReference = OptionalText(sourceReference);
        PublishedAtUtc = publishedAtUtc?.ToUniversalTime();
        CollectedAtUtc = DateTimeOffset.UtcNow;
        IsSampleData = isSampleData;
        Id = Guid.NewGuid();
    }

    public Guid Id
    {
        get; private set;
    }

    public Guid SearchQueryId
    {
        get; private set;
    }

    public string Platform
    {
        get; private set;
    }

    public string PostText
    {
        get; private set;
    }

    public string? SourceReference
    {
        get; private set;
    }

    public DateTimeOffset? PublishedAtUtc
    {
        get; private set;
    }

    public DateTimeOffset CollectedAtUtc
    {
        get; private set;
    }

    public bool IsSampleData
    {
        get; private set;
    }

    private static string RequiredText(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        return value.Trim();
    }

    private static string? OptionalText(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
