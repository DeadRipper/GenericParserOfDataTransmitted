namespace UniversalParser.Api.Models;

/// <summary>
/// Supported content formats that the parser endpoint can decode.
/// New formats can be added here and wired up in <see cref="Services.ContentParserFactory"/>.
/// </summary>
public enum ContentType
{
    CSV,
    INTERNAL_JSON
}
