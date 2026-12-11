namespace Amanet.Infrastructure.Providers;

public interface IOpenAiChatCompletionClient
{
    Task<string> CompleteJsonAsync(
        string systemPrompt,
        string userPrompt,
        string schemaName,
        string jsonSchema,
        CancellationToken cancellationToken);
}
