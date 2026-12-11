using Amanet.Domain.LifeEvents;
using Amanet.Domain.Outreach;
using Amanet.Domain.SocialPosts;
using Amanet.Infrastructure.Providers;
using Xunit;

namespace Amanet.Api.Tests;

public sealed class OpenAiProviderTests
{
    [Fact]
    public async Task Analyzer_MapsStructuredResponseToExistingDomainTypes()
    {
        var client = new MockOpenAiChatCompletionClient("""
            {"lifeEventType":"newBaby","confidence":0.94,"explanation":"The author says their baby arrived.","relevantContext":"Our baby arrived this morning."}
            """);
        var post = new SocialPost(Guid.NewGuid(), "example", "Our baby arrived this morning.");

        var result = await new OpenAiLifeEventAnalyzer(client).AnalyzeAsync(post, CancellationToken.None);

        Assert.Equal(LifeEventType.NewBaby, result.LifeEventType);
        Assert.Equal(0.94m, result.Confidence);
        Assert.Equal("Our baby arrived this morning.", result.RelevantContext);
        Assert.Contains(post.PostText, client.LastUserPrompt);
    }

    [Fact]
    public async Task Analyzer_RejectsUnknownEnumAndOutOfRangeConfidence()
    {
        var invalidEnumClient = new MockOpenAiChatCompletionClient("""
            {"lifeEventType":"unknown","confidence":0.7,"explanation":"evidence","relevantContext":"context"}
            """);
        var post = new SocialPost(Guid.NewGuid(), "example", "Post text.");

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            new OpenAiLifeEventAnalyzer(invalidEnumClient).AnalyzeAsync(post, CancellationToken.None));

        var invalidConfidenceClient = new MockOpenAiChatCompletionClient("""
            {"lifeEventType":"other","confidence":1.2,"explanation":"evidence","relevantContext":"context"}
            """);
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            new OpenAiLifeEventAnalyzer(invalidConfidenceClient).AnalyzeAsync(post, CancellationToken.None));
    }

    [Fact]
    public async Task OutreachGenerator_ReturnsValidatedMessageDraft()
    {
        var client = new MockOpenAiChatCompletionClient("""
            {"message":"I saw your post about opening your bakery. Wishing you a smooth start."}
            """);
        var post = new SocialPost(Guid.NewGuid(), "example", "We opened our bakery today!");
        var analysis = new LifeEventAnalysis(
            post.Id,
            LifeEventType.BusinessStart,
            0.88m,
            "The author says the bakery opened.",
            "We opened our bakery today!");

        var result = await new OpenAiOutreachMessageGenerator(client)
            .GenerateDraftAsync(post, analysis, CancellationToken.None);

        Assert.Contains("bakery", result);
        Assert.Contains("BusinessStart", client.LastUserPrompt);
        Assert.Contains("only a draft", client.LastSystemPrompt, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task OutreachGenerator_RejectsEmptyMessage()
    {
        var client = new MockOpenAiChatCompletionClient("""{"message":"  "}""");
        var post = new SocialPost(Guid.NewGuid(), "example", "A post.");
        var analysis = new LifeEventAnalysis(post.Id, LifeEventType.Other, 0.2m, "No clear event.", "No event stated.");

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            new OpenAiOutreachMessageGenerator(client).GenerateDraftAsync(post, analysis, CancellationToken.None));
    }

    private sealed class MockOpenAiChatCompletionClient(string response) : IOpenAiChatCompletionClient
    {
        public string LastSystemPrompt { get; private set; } = string.Empty;
        public string LastUserPrompt { get; private set; } = string.Empty;

        public Task<string> CompleteJsonAsync(
            string systemPrompt,
            string userPrompt,
            string schemaName,
            string jsonSchema,
            CancellationToken cancellationToken)
        {
            LastSystemPrompt = systemPrompt;
            LastUserPrompt = userPrompt;
            Assert.False(string.IsNullOrWhiteSpace(schemaName));
            Assert.Contains("additionalProperties", jsonSchema);
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(response);
        }
    }
}
