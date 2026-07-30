namespace UniversalParser.Api.Models;

/// <summary>
/// Incoming payload for POST /api/v1/parse-content.
/// </summary>
/// <param name="Type">Declared format of the payload carried in <see cref="Content"/>.</param>
/// <param name="Content">Raw payload, Base64-encoded.</param>
public record ParseContentRequest(ContentType Type, string Content);
