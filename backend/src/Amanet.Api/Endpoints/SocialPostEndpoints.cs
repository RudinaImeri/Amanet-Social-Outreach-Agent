using Amanet.Api.Contracts;
using Amanet.Application.LifeEvents;
using Amanet.Application.SocialPosts;

namespace Amanet.Api.Endpoints;

public static class SocialPostEndpoints
{
    public static IEndpointRouteBuilder MapSocialPostEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/posts").WithTags("Social posts");

        group.MapGet("/{id:guid}", async (Guid id, SocialPostService service, CancellationToken cancellationToken) =>
                Results.Ok(ApiResponseMappings.ToResponse(await service.GetAsync(id, cancellationToken))))
            .WithName("GetSocialPost")
            .Produces<SocialPostResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/{id:guid}/analyses", async (
                Guid id,
                LifeEventAnalysisService service,
                CancellationToken cancellationToken) =>
            {
                var analysis = await service.AnalyzePostAsync(id, cancellationToken);
                return Results.Created($"/api/analyses/{analysis.Id}", ApiResponseMappings.ToResponse(analysis));
            })
            .WithName("AnalyzeSocialPost")
            .WithSummary("Analyze a post when a real life-event analysis provider is configured.")
            .Produces<LifeEventAnalysisResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        return endpoints;
    }
}
