using Amanet.Application.Abstractions.Persistence;
using Amanet.Application.Abstractions.Providers;
using Amanet.Infrastructure.Persistence;
using Amanet.Infrastructure.Providers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Amanet.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string? connectionString,
        string? openAiApiKey = null,
        string? openAiModel = null)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "The database connection string is missing. Set ConnectionStrings__AmanetDatabase.");
            }

            options.UseSqlServer(connectionString);
        });

        services.AddScoped<IAmanetDataStore, EfAmanetDataStore>();
        services.AddScoped<ISocialPostSearchProvider, SocialPostSearchProviderNotConfigured>();
        if (string.IsNullOrWhiteSpace(openAiApiKey))
        {
            services.AddScoped<ILifeEventAnalyzer, LifeEventAnalyzerNotConfigured>();
            services.AddScoped<IOutreachMessageGenerator, OutreachMessageGeneratorNotConfigured>();
        }
        else
        {
            services.AddSingleton<IOpenAiChatCompletionClient>(_ =>
                new OpenAiChatCompletionClient(openAiApiKey, openAiModel ?? "gpt-4o-mini"));
            services.AddScoped<ILifeEventAnalyzer, OpenAiLifeEventAnalyzer>();
            services.AddScoped<IOutreachMessageGenerator, OpenAiOutreachMessageGenerator>();
        }

        return services;
    }
}
