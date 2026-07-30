namespace UniversalParser.Api.Services;

/// <summary>
/// Contract implemented by every format-specific parser (CSV, INTERNAL_JSON, future formats...).
/// </summary>
public interface IContentParser
{
    /// <summary>
    /// Parses the already Base64-decoded, UTF-8 text content.
    /// Implementations should throw on malformed input; the caller turns that into a 400 response.
    /// </summary>
    ParseResult Parse(string rawContent);
}
