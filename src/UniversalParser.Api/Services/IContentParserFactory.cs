using UniversalParser.Api.Models;

namespace UniversalParser.Api.Services;

/// <summary>
/// Resolves the correct <see cref="IContentParser"/> for a requested <see cref="ContentType"/>.
/// </summary>
public interface IContentParserFactory
{
    /// <exception cref="NotSupportedException">Thrown when no parser is registered for the type.</exception>
    IContentParser GetParser(ContentType type);
}
