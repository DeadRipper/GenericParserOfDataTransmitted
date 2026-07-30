namespace UniversalParser.Api.Models;

/// <summary>
/// Unified response envelope returned by POST /api/v1/parse-content.
/// </summary>
public class ParseContentResponse
{
    /// <summary>"success" for a completed parse.</summary>
    public string Status { get; init; } = "success";

    /// <summary>Number of parsed rows (CSV) or top-level items (JSON array = length, JSON object = 1).</summary>
    public int Count { get; init; }

    /// <summary>The parsed data, shaped differently per content type but always JSON-serializable.</summary>
    public object? Data { get; init; }
}

/// <summary>
/// Unified error envelope returned for 4xx responses.
/// </summary>
public class ParseErrorResponse
{
    public string Status { get; init; } = "error";

    public string Message { get; init; } = string.Empty;
}
