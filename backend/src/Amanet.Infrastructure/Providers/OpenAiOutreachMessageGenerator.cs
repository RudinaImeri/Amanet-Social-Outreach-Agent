using System.Text.Json;
using Amanet.Application.Abstractions.Providers;
using Amanet.Domain.LifeEvents;
using Amanet.Domain.SocialPosts;

namespace Amanet.Infrastructure.Providers;

public sealed class OpenAiOutreachMessageGenerator(IOpenAiChatCompletionClient client)
    : IOutreachMessageGenerator
{
    private const string Schema = """
        {
          "type": "object",
          "properties": { "message": { "type": "string" } },
          "required": ["message"],
          "additionalProperties": false
        }
        """;

    public async Task<string> GenerateDraftAsync(
        SocialPost post,
        LifeEventAnalysis analysis,
        CancellationToken cancellationToken)
    {
        var systemPrompt = """
            Write one concise, thoughtful outreach message draft based only on the supplied post and analysis.
            Do not invent personal details, relationships, needs, or familiarity. Do not make a sales pitch, apply
            pressure, or claim the sender can provide help they did not specify. For bereavement, use gentle,
            non-promotional language, avoid clichés and requests for a response, and do not mention products or
            business opportunities. This is only a draft for a human reviewer and must not imply it was sent.
            """;
        var userPrompt = $"""
            Post text:
            {post.PostText}

            Detected event: {analysis.LifeEventType}
            Evidence explanation: {analysis.Rationale}
            Relevant post context: {analysis.RelevantContext}
            """;

        var json = await client.CompleteJsonAsync(
            systemPrompt,
            userPrompt,
            "outreach_message",
            Schema,
            cancellationToken);

        MessageResponse? response;
        try
        {
            response = JsonSerializer.Deserialize<MessageResponse>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        }
        catch (JsonException exception)
        {
            throw new InvalidOperationException("OpenAI returned invalid outreach message JSON.", exception);
        }

        if (string.IsNullOrWhiteSpace(response?.Message) || response.Message.Trim().Length > 5_000)
        {
            throw new InvalidOperationException("OpenAI returned an outreach message outside the accepted limits.");
        }

        return response.Message.Trim();
    }

    private sealed record MessageResponse(string Message);
}
