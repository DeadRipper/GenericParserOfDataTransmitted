namespace UniversalParser.Api.Services;

/// <summary>
/// Result produced by an <see cref="IContentParser"/> implementation.
/// </summary>
public class ParseResult
{
    public int Count { get; init; }

    public object? Data { get; init; }
}
