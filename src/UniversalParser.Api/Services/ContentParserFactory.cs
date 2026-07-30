using UniversalParser.Api.Models;

namespace UniversalParser.Api.Services;

/// <summary>
/// Maps a <see cref="ContentType"/> to its parser. To support a new format,
/// implement <see cref="IContentParser"/> and add one line here.
/// </summary>
public class ContentParserFactory : IContentParserFactory
{
    private readonly IReadOnlyDictionary<ContentType, IContentParser> _parsers;

    public ContentParserFactory()
    {
        _parsers = new Dictionary<ContentType, IContentParser>
        {
            [ContentType.CSV] = new CsvContentParser(),
            [ContentType.INTERNAL_JSON] = new JsonContentParser()
        };
    }

    public IContentParser GetParser(ContentType type)
    {
        if (_parsers.TryGetValue(type, out var parser))
        {
            return parser;
        }

        throw new NotSupportedException($"Content type '{type}' is not supported.");
    }
}
