using System.ComponentModel.DataAnnotations;

namespace Amanet.Api.Validation;

public sealed class RequestValidationFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);

        foreach (var argument in context.Arguments)
        {
            if (argument is null || argument is CancellationToken || argument.GetType().IsPrimitive || argument is string)
            {
                continue;
            }

            var results = new List<ValidationResult>();
            var valid = Validator.TryValidateObject(argument, new ValidationContext(argument), results, validateAllProperties: true);
            if (valid)
            {
                continue;
            }

            foreach (var result in results)
            {
                var members = result.MemberNames.DefaultIfEmpty(string.Empty);
                foreach (var member in members)
                {
                    if (!errors.TryGetValue(member, out var messages))
                    {
                        messages = [];
                        errors[member] = messages;
                    }

                    messages.Add(result.ErrorMessage ?? "The supplied value is invalid.");
                }
            }
        }

        if (errors.Count > 0)
        {
            return Results.ValidationProblem(
                errors.ToDictionary(entry => entry.Key, entry => entry.Value.ToArray()),
                title: "Request validation failed.");
        }

        return await next(context);
    }
}
