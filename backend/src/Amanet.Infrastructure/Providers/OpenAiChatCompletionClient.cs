using OpenAI.Chat;

namespace Amanet.Infrastructure.Providers;

public sealed class OpenAiChatCompletionClient(string apiKey, string model) : IOpenAiChatCompletionClient
{
    private static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(45);
    private readonly ChatClient _chatClient = new(model, apiKey);

    public async Task<string> CompleteJsonAsync(
        string systemPrompt,
        string userPrompt,
        string schemaName,
        string jsonSchema,
        CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(RequestTimeout);

        var options = new ChatCompletionOptions
        {
            ResponseFormat = ChatResponseFormat.CreateJsonSchemaFormat(
                jsonSchemaFormatName: schemaName,
                jsonSchema: BinaryData.FromString(jsonSchema),
                jsonSchemaIsStrict: true)
        };

        try
        {
            var result = await _chatClient.CompleteChatAsync(
                [new SystemChatMessage(systemPrompt), new UserChatMessage(userPrompt)],
                options,
                timeout.Token);

            var completion = result.Value;
            if (completion.Content.Count != 1 || string.IsNullOrWhiteSpace(completion.Content[0].Text))
            {
                throw new InvalidOperationException("OpenAI returned an empty or unsupported structured response.");
            }

            return completion.Content[0].Text;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException("OpenAI did not respond within the configured 45-second timeout.");
        }
    }
}
