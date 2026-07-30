using System.Text.Json;
using UniversalParser.Api.Services;
using Xunit;

namespace UniversalParser.Api.Tests;

public class JsonContentParserTests
{
    private readonly JsonContentParser _parser = new();

    [Fact]
    public void Parse_JsonArray_CountEqualsArrayLength()
    {
        var json = "[{\"id\":1},{\"id\":2},{\"id\":3}]";

        var result = _parser.Parse(json);

        Assert.Equal(3, result.Count);
        var element = Assert.IsType<JsonElement>(result.Data);
        Assert.Equal(JsonValueKind.Array, element.ValueKind);
    }

    [Fact]
    public void Parse_JsonObject_CountEqualsOne()
    {
        var json = "{\"id\":1,\"name\":\"test\"}";

        var result = _parser.Parse(json);

        Assert.Equal(1, result.Count);
    }

    [Fact]
    public void Parse_InvalidJson_Throws()
    {
        var invalidJson = "{not valid json";

        Assert.ThrowsAny<JsonException>(() => _parser.Parse(invalidJson));
    }
}
