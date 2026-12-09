using Amanet.Application.Abstractions.Persistence;
using Amanet.Application.Abstractions.Providers;
using Amanet.Infrastructure.Persistence;
using Amanet.Infrastructure.Providers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Amanet.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string? connectionString)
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
        services.AddScoped<ILifeEventAnalyzer, LifeEventAnalyzerNotConfigured>();
        services.AddScoped<IOutreachMessageGenerator, OutreachMessageGeneratorNotConfigured>();

        return services;
    }
}
