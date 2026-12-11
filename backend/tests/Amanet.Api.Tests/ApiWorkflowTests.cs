using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Amanet.Domain.LifeEvents;
using Amanet.Domain.Outreach;
using Amanet.Domain.Search;
using Amanet.Domain.SocialPosts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Amanet.Api.Tests;

public sealed class ApiWorkflowTests
{
    [Fact]
    public async Task SearchQuery_CanBeCreatedAndRetrieved()
    {
        var store = new InMemoryAmanetDataStore();
        using var factory = CreateFactory(store);
        using var client = factory.CreateClient();

        var createResponse = await client.PostAsJsonAsync("/api/search-queries", new
        {
            queryText = " #newbaby "
        });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = JsonDocument.Parse(await createResponse.Content.ReadAsStringAsync());
        var queryId = created.RootElement.GetProperty("id").GetGuid();
        Assert.Equal("#newbaby", created.RootElement.GetProperty("queryText").GetString());
        Assert.Equal("pending", created.RootElement.GetProperty("status").GetString());

        var getResponse = await client.GetAsync($"/api/search-queries/{queryId}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Fact]
    public async Task SearchQuery_RejectsInvalidRequestWithValidationProblem()
    {
        using var factory = CreateFactory(new InMemoryAmanetDataStore());
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/search-queries", new
        {
            queryText = " "
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task SearchExecution_ReturnsServiceUnavailableUntilProviderIsConfigured()
    {
        var store = new InMemoryAmanetDataStore();
        var query = new SearchQuery("#housewarming");
        store.Seed(query);
        using var factory = CreateFactory(store);
        using var client = factory.CreateClient();

        var response = await client.PostAsync($"/api/search-queries/{query.Id}/search", content: null);

        Assert.True(response.StatusCode == HttpStatusCode.ServiceUnavailable,
            $"Expected 503, got {(int)response.StatusCode}: {await response.Content.ReadAsStringAsync()}");
        var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Contains("No external request was made", document.RootElement.GetProperty("detail").GetString());
        Assert.Equal(SearchQueryStatus.Pending, query.Status);
    }

    [Fact]
    public async Task Analysis_ReturnsServiceUnavailableUntilAnalyzerIsConfigured()
    {
        var store = new InMemoryAmanetDataStore();
        var post = new SocialPost(Guid.NewGuid(), "example", "A post supplied by a test.");
        store.Seed(post);
        using var factory = CreateFactory(store);
        using var client = factory.CreateClient();

        var response = await client.PostAsync($"/api/posts/{post.Id}/analyses", content: null);

        Assert.True(response.StatusCode == HttpStatusCode.ServiceUnavailable,
            $"Expected 503, got {(int)response.StatusCode}: {await response.Content.ReadAsStringAsync()}");
    }

    [Fact]
    public async Task SuggestionApprovalIsHumanOnlyAndCannotBeRepeatedOrSent()
    {
        var store = CreateReviewStore(out var suggestion);
        using var factory = CreateFactory(store);
        using var client = factory.CreateClient();

        var response = await client.PostAsync($"/api/suggestions/{suggestion.Id}/approve", content: null);

        Assert.True(response.StatusCode == HttpStatusCode.OK,
            $"Expected 200, got {(int)response.StatusCode}: {await response.Content.ReadAsStringAsync()}");
        var approved = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("approved", approved.RootElement.GetProperty("status").GetString());

        var repeat = await client.PostAsync($"/api/suggestions/{suggestion.Id}/approve", content: null);
        Assert.Equal(HttpStatusCode.Conflict, repeat.StatusCode);

        var send = await client.PostAsync($"/api/suggestions/{suggestion.Id}/send", content: null);
        Assert.Equal(HttpStatusCode.NotFound, send.StatusCode);
    }

    [Fact]
    public async Task SuggestionCanBeEditedByReviewer()
    {
        var store = CreateReviewStore(out var suggestion);
        using var factory = CreateFactory(store);
        using var client = factory.CreateClient();

        var response = await client.PutAsJsonAsync(
            $"/api/suggestions/{suggestion.Id}/edit",
            new
            {
                message = "A reviewer-edited message."
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var edited = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("edited", edited.RootElement.GetProperty("status").GetString());
        Assert.Equal("A reviewer-edited message.", edited.RootElement.GetProperty("reviewedMessage").GetString());
    }

    [Fact]
    public async Task SuggestionCanBeRejectedByReviewer()
    {
        var store = CreateReviewStore(out var suggestion);
        using var factory = CreateFactory(store);
        using var client = factory.CreateClient();

        var response = await client.PostAsync($"/api/suggestions/{suggestion.Id}/reject", content: null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var rejected = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("rejected", rejected.RootElement.GetProperty("status").GetString());
    }

    private static WebApplicationFactory<Program> CreateFactory(InMemoryAmanetDataStore store) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureLogging(logging => logging.ClearProviders());
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<Amanet.Application.Abstractions.Persistence.IAmanetDataStore>();
                services.AddSingleton<Amanet.Application.Abstractions.Persistence.IAmanetDataStore>(store);
            });
        });

    private static InMemoryAmanetDataStore CreateReviewStore(out OutreachSuggestion suggestion)
    {
        var store = new InMemoryAmanetDataStore();
        var post = new SocialPost(Guid.NewGuid(), "example", "A post for a reviewed suggestion.");
        var analysis = new LifeEventAnalysis(
            post.Id,
            LifeEventType.NewBaby,
            0.9m,
            "Seeded by an API test.",
            "The post explicitly mentions a new child.");
        suggestion = new OutreachSuggestion(analysis.Id, "A test-only draft.");
        store.Seed(post);
        store.Seed(analysis);
        store.Seed(suggestion);
        return store;
    }
}
