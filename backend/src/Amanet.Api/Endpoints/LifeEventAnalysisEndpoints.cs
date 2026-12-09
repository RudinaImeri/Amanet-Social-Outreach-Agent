using Amanet.Api.Contracts;
using Amanet.Api.Validation;
using Amanet.Application.LifeEvents;
using Amanet.Application.Outreach;

namespace Amanet.Api.Endpoints;

public static class LifeEventAnalysisEndpoints
{
    public static IEndpointRouteBuilder MapLifeEventAnalysisEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/analyses")
            .WithTags("Life event analyses")
            .AddEndpointFilter<RequestValidationFilter>();

        group.MapGet("/{id:guid}", async (
                Guid id,
                LifeEventAnalysisService service,
                CancellationToken cancellationToken) =>
                Results.Ok(ApiResponseMappings.ToResponse(await service.GetAsync(id, cancellationToken))))
            .WithName("GetLifeEventAnalysis")
            .Produces<LifeEventAnalysisResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/{id:guid}/suggestions", async (
                Guid id,
                OutreachSuggestionService service,
                CancellationToken cancellationToken) =>
            {
                var suggestion = await service.GenerateAsync(id, cancellationToken);
                return Results.Created($"/api/suggestions/{suggestion.Id}", ApiResponseMappings.ToResponse(suggestion));
            })
            .WithName("GenerateOutreachSuggestion")
            .WithSummary("Generate a draft when a real message-generation provider is configured.")
            .Produces<OutreachSuggestionResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        return endpoints;
    }
}
