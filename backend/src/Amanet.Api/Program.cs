using System.Text.Json;
using System.Text.Json.Serialization;
using Amanet.Api.Endpoints;
using Amanet.Api.Errors;
using Amanet.Application.LifeEvents;
using Amanet.Application.Outreach;
using Amanet.Application.SearchQueries;
using Amanet.Application.SocialPosts;
using Amanet.Infrastructure;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(
    builder.Configuration.GetConnectionString("AmanetDatabase"),
    builder.Configuration["OpenAI:ApiKey"],
    builder.Configuration["OpenAI:Model"]);
builder.Services.AddScoped<SearchQueryService>();
builder.Services.AddScoped<SocialPostService>();
builder.Services.AddScoped<LifeEventAnalysisService>();
builder.Services.AddScoped<OutreachSuggestionService>();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Amanet Social Outreach Agent API",
        Version = "v1",
        Description = "API for discovering public social posts, identifying life events, and preparing outreach suggestions for human review. Messages are never sent automatically."
    });
});

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Amanet Social Outreach Agent API v1");
    });
}

app.MapGet("/health", () => Results.Ok(new { status = "ok" }))
    .WithName("HealthCheck");

app.MapSearchQueryEndpoints();
app.MapSocialPostEndpoints();
app.MapLifeEventAnalysisEndpoints();
app.MapOutreachSuggestionEndpoints();

app.Run();

public partial class Program;
