namespace Amanet.Domain.Search;

public sealed class SearchQuery
{
    private SearchQuery()
    {
        QueryText = string.Empty;
    }

    public SearchQuery(string queryText)
    {
        QueryText = RequiredText(queryText, nameof(queryText));
        Id = Guid.NewGuid();
        CreatedAtUtc = DateTimeOffset.UtcNow;
        Status = SearchQueryStatus.Pending;
    }

    public Guid Id
    {
        get; private set;
    }

    public string QueryText
    {
        get; private set;
    }

    public DateTimeOffset CreatedAtUtc
    {
        get; private set;
    }

    public SearchQueryStatus Status
    {
        get; private set;
    }

    public void MarkCompleted()
    {
        EnsurePending();
        Status = SearchQueryStatus.Completed;
    }

    public void MarkFailed()
    {
        EnsurePending();
        Status = SearchQueryStatus.Failed;
    }

    private void EnsurePending()
    {
        if (Status != SearchQueryStatus.Pending)
        {
            throw new InvalidOperationException("Only a pending search query can be completed or failed.");
        }
    }

    private static string RequiredText(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        return value.Trim();
    }
}
