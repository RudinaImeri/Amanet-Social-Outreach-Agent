using Amanet.Api.Contracts;
using Amanet.Api.Validation;
using Amanet.Application.SearchQueries;

namespace Amanet.Api.Endpoints;

public static class SearchQueryEndpoints
{
    public static IEndpointRouteBuilder MapSearchQueryEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/search-queries")
            .WithTags("Search queries")
            .AddEndpointFilter<RequestValidationFilter>();

        group.MapPost("/", async (
                CreateSearchQueryRequest request,
                SearchQueryService service,
                CancellationToken cancellationToken) =>
            {
                var query = await service.CreateAsync(request.QueryText!, cancellationToken);
                var response = ApiResponseMappings.ToResponse(query);
                return Results.Created($"/api/search-queries/{query.Id}", response);
            })
            .WithName("CreateSearchQuery")
            .WithSummary("Save a keyword or hashtag search query.")
            .Produces<SearchQueryResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem();

        group.MapGet("/", async (SearchQueryService service, CancellationToken cancellationToken) =>
                Results.Ok((await service.ListAsync(cancellationToken)).Select(ApiResponseMappings.ToResponse)))
            .WithName("ListSearchQueries")
            .WithSummary("List saved search queries.")
            .Produces<IReadOnlyList<SearchQueryResponse>>();

        group.MapGet("/{id:guid}", async (Guid id, SearchQueryService service, CancellationToken cancellationToken) =>
                Results.Ok(ApiResponseMappings.ToResponse(await service.GetAsync(id, cancellationToken))))
            .WithName("GetSearchQuery")
            .Produces<SearchQueryResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/{id:guid}/search", async (
                Guid id,
                SearchQueryService service,
                CancellationToken cancellationToken) =>
            {
                var count = await service.ExecuteAsync(id, cancellationToken);
                var query = await service.GetAsync(id, cancellationToken);
                return Results.Ok(new SearchExecutionResponse(query.Id, query.Status, count));
            })
            .WithName("ExecuteSearchQuery")
            .WithSummary("Search public posts when a real social search provider is configured.")
            .Produces<SearchExecutionResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        group.MapGet("/{id:guid}/posts", async (
                Guid id,
                Amanet.Application.SocialPosts.SocialPostService service,
                CancellationToken cancellationToken) =>
                Results.Ok((await service.ListForQueryAsync(id, cancellationToken)).Select(ApiResponseMappings.ToResponse)))
            .WithName("ListPostsForSearchQuery")
            .WithSummary("Retrieve posts already stored for a search query.")
            .Produces<IReadOnlyList<SocialPostResponse>>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        return endpoints;
    }
}
