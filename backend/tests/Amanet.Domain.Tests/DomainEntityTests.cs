using Amanet.Domain.LifeEvents;
using Amanet.Domain.Outreach;
using Amanet.Domain.Search;
using Amanet.Domain.SocialPosts;
using Xunit;

namespace Amanet.Domain.Tests;

public sealed class DomainEntityTests
{
    [Fact]
    public void SearchQuery_TrimsText_AndCanOnlyFinishOnce()
    {
        var query = new SearchQuery("  #newbaby  ");

        Assert.Equal("#newbaby", query.QueryText);
        Assert.Equal(SearchQueryStatus.Pending, query.Status);

        query.MarkCompleted();

        Assert.Equal(SearchQueryStatus.Completed, query.Status);
        Assert.Throws<InvalidOperationException>(query.MarkFailed);
    }

    [Fact]
    public void SocialPost_RequiresParentQuery_AndPreservesSampleLabel()
    {
        Assert.Throws<ArgumentException>(() => new SocialPost(Guid.Empty, "Demo", "Sample post"));

        var post = new SocialPost(Guid.NewGuid(), "Demo", "A sample post", isSampleData: true);

        Assert.True(post.IsSampleData);
        Assert.Equal("A sample post", post.PostText);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1.01)]
    public void LifeEventAnalysis_RejectsConfidenceOutsideZeroToOne(decimal confidence)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new LifeEventAnalysis(
                Guid.NewGuid(),
                LifeEventType.NewBaby,
                confidence,
                "Evidence from the post.",
                "The post explicitly describes this event."));
    }

    [Fact]
    public void OutreachSuggestion_AllowsOneHumanReviewDecision_AndDoesNotSend()
    {
        var suggestion = new OutreachSuggestion(Guid.NewGuid(), "Congratulations!");

        suggestion.Edit("  Congratulations on your new arrival!  ");

        Assert.Equal(ReviewStatus.Edited, suggestion.Status);
        Assert.Equal("Congratulations on your new arrival!", suggestion.ReviewedMessage);
        Assert.NotNull(suggestion.ReviewedAtUtc);
        Assert.Throws<InvalidOperationException>(suggestion.Approve);
    }
}
