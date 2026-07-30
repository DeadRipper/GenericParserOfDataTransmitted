using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using UniversalParser.Api.Models;
using UniversalParser.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Serialize/deserialize the ContentType enum as its string name ("CSV", "INTERNAL_JSON")
// instead of a numeric value, both for request binding and for responses.
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddSingleton<IContentParserFactory, ContentParserFactory>();

var app = builder.Build();

app.MapPost("/api/v1/parse-content", (ParseContentRequest? request, IContentParserFactory parserFactory) =>
{
    // 1. Basic payload validation.
    if (request is null || string.IsNullOrWhiteSpace(request.Content))
    {
        return Results.BadRequest(new ParseErrorResponse
        {
            Message = "Request body must contain non-empty 'type' and 'content' fields."
        });
    }

    // 2. Resolve a parser for the requested type (400 if unsupported).
    IContentParser parser;
    try
    {
        parser = parserFactory.GetParser(request.Type);
    }
    catch (NotSupportedException ex)
    {
        return Results.BadRequest(new ParseErrorResponse { Message = ex.Message });
    }

    // 3. Decode Base64 -> UTF-8 text.
    string decodedContent;
    try
    {
        var bytes = Convert.FromBase64String(request.Content);
        decodedContent = Encoding.UTF8.GetString(bytes);
    }
    catch (FormatException)
    {
        return Results.BadRequest(new ParseErrorResponse
        {
            Message = "The 'content' field is not a valid Base64 string."
        });
    }

    // 4. Run the format-specific parser and return a unified response.
    try
    {
        var result = parser.Parse(decodedContent);

        return Results.Ok(new ParseContentResponse
        {
            Status = "success",
            Count = result.Count,
            Data = result.Data
        });
    }
    catch (JsonException ex)
    {
        return Results.BadRequest(new ParseErrorResponse
        {
            Message = $"Invalid JSON content: {ex.Message}"
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new ParseErrorResponse
        {
            Message = $"Failed to parse content as {request.Type}: {ex.Message}"
        });
    }
})
.WithName("ParseContent");

app.MapGet("/", () => Results.Ok(new { service = "UniversalParser.Api", status = "running" }));

app.Run();

// Exposed for WebApplicationFactory-based integration tests.
public partial class Program
{
}
