using System.Text.Json;

namespace UniversalParser.Api.Services;

/// <summary>
/// Validates and deserializes the INTERNAL_JSON format using System.Text.Json.
/// Any malformed JSON throws a <see cref="JsonException"/>, which the endpoint
/// turns into a 400 response.
/// </summary>
public class JsonContentParser : IContentParser
{
    public ParseResult Parse(string rawContent)
    {
        using var document = JsonDocument.Parse(rawContent);

        // Clone so the JsonElement stays valid after `document` is disposed.
        var root = document.RootElement.Clone();

        var count = root.ValueKind switch
        {
            JsonValueKind.Array => root.GetArrayLength(),
            JsonValueKind.Object => 1,
            JsonValueKind.Null => 0,
            _ => 1
        };

        return new ParseResult
        {
            Count = count,
            Data = root
        };
    }
}
