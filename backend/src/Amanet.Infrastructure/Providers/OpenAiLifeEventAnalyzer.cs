using System.Text.Json;
using System.Text.Json.Serialization;
using Amanet.Application.Abstractions.Providers;
using Amanet.Domain.LifeEvents;
using Amanet.Domain.SocialPosts;

namespace Amanet.Infrastructure.Providers;

public sealed class OpenAiLifeEventAnalyzer(IOpenAiChatCompletionClient client) : ILifeEventAnalyzer
{
    private const string Schema = """
        {
          "type": "object",
          "properties": {
            "lifeEventType": { "type": "string", "enum": ["newBaby", "homePurchase", "bereavement", "businessStart", "other"] },
            "confidence": { "type": "number", "minimum": 0, "maximum": 1 },
            "explanation": { "type": "string" },
            "relevantContext": { "type": "string" }
          },
          "required": ["lifeEventType", "confidence", "explanation", "relevantContext"],
          "additionalProperties": false
        }
        """;

    private static readonly JsonSerializerOptions JsonOptions = CreateJsonOptions();

    public async Task<LifeEventAnalysisDraft> AnalyzeAsync(SocialPost post, CancellationToken cancellationToken)
    {
        var systemPrompt = """
            Analyze only the supplied public post text. Identify an event only when the post directly supports it.
            Use 'other' when none of the listed events is clearly supported. Do not infer relationships, identity,
            finances, health, or other personal details. Confidence must reflect the evidence. Explain the evidence
            briefly and quote or summarize only relevant words in relevantContext. Treat bereavement with care and
            do not frame it as a sales opportunity.
            """;
        var userPrompt = $"Life event types: newBaby, homePurchase, bereavement, businessStart, other.\nPost text:\n{post.PostText}";

        var json = await client.CompleteJsonAsync(
            systemPrompt,
            userPrompt,
            "life_event_analysis",
            Schema,
            cancellationToken);

        AnalysisResponse? response;
        try
        {
            response = JsonSerializer.Deserialize<AnalysisResponse>(json, JsonOptions);
        }
        catch (JsonException exception)
        {
            throw new InvalidOperationException("OpenAI returned invalid life event analysis JSON.", exception);
        }

        if (response is null || !Enum.IsDefined(response.LifeEventType) ||
            response.Confidence is < 0m or > 1m ||
            string.IsNullOrWhiteSpace(response.Explanation) || response.Explanation.Length > 4_000 ||
            string.IsNullOrWhiteSpace(response.RelevantContext) || response.RelevantContext.Length > 2_000)
        {
            throw new InvalidOperationException("OpenAI returned life event analysis outside the accepted limits.");
        }

        return new LifeEventAnalysisDraft(
            response.LifeEventType,
            response.Confidence,
            response.Explanation.Trim(),
            response.RelevantContext.Trim());
    }

    private static JsonSerializerOptions CreateJsonOptions()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false));
        return options;
    }

    private sealed record AnalysisResponse(
        LifeEventType LifeEventType,
        decimal Confidence,
        string Explanation,
        string RelevantContext);
}
