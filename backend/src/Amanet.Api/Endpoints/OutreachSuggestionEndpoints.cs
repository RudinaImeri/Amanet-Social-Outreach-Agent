using Amanet.Api.Contracts;
using Amanet.Api.Validation;
using Amanet.Application.Outreach;
using Amanet.Domain.Outreach;

namespace Amanet.Api.Endpoints;

public static class OutreachSuggestionEndpoints
{
    public static IEndpointRouteBuilder MapOutreachSuggestionEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/suggestions")
            .WithTags("Outreach suggestions")
            .AddEndpointFilter<RequestValidationFilter>();

        group.MapGet("/", async (
                string? status,
                OutreachSuggestionService service,
                CancellationToken cancellationToken) =>
            {
                ReviewStatus? filter = null;
                if (status is not null)
                {
                    if (!Enum.TryParse<ReviewStatus>(status, ignoreCase: true, out var parsed) || !Enum.IsDefined(parsed))
                    {
                        return Results.ValidationProblem(
                            new Dictionary<string, string[]> { ["status"] = ["Status must be PendingReview, Approved, Edited, or Rejected."] },
                            title: "Request validation failed.");
                    }

                    filter = parsed;
                }

                var suggestions = await service.ListAsync(filter, cancellationToken);
                return Results.Ok(suggestions.Select(ApiResponseMappings.ToResponse));
            })
            .WithName("ListOutreachSuggestions")
            .Produces<IReadOnlyList<OutreachSuggestionResponse>>()
            .ProducesValidationProblem();

        group.MapGet("/{id:guid}", async (
                Guid id,
                OutreachSuggestionService service,
                CancellationToken cancellationToken) =>
                Results.Ok(ApiResponseMappings.ToResponse(await service.GetAsync(id, cancellationToken))))
            .WithName("GetOutreachSuggestion")
            .Produces<OutreachSuggestionResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/{id:guid}/approve", async (
                Guid id,
                OutreachSuggestionService service,
                CancellationToken cancellationToken) =>
                Results.Ok(ApiResponseMappings.ToResponse(await service.ApproveAsync(id, cancellationToken))))
            .WithName("ApproveOutreachSuggestion")
            .WithSummary("Record a human approval. This endpoint does not send a message.")
            .Produces<OutreachSuggestionResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPut("/{id:guid}/edit", async (
                Guid id,
                EditOutreachSuggestionRequest request,
                OutreachSuggestionService service,
                CancellationToken cancellationToken) =>
                Results.Ok(ApiResponseMappings.ToResponse(await service.EditAsync(id, request.Message!, cancellationToken))))
            .WithName("EditOutreachSuggestion")
            .WithSummary("Save a human-edited draft for review. This endpoint does not send a message.")
            .Produces<OutreachSuggestionResponse>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPost("/{id:guid}/reject", async (
                Guid id,
                OutreachSuggestionService service,
                CancellationToken cancellationToken) =>
                Results.Ok(ApiResponseMappings.ToResponse(await service.RejectAsync(id, cancellationToken))))
            .WithName("RejectOutreachSuggestion")
            .Produces<OutreachSuggestionResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        return endpoints;
    }
}
