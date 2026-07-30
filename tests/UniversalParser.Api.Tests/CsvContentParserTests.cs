using UniversalParser.Api.Services;
using Xunit;

namespace UniversalParser.Api.Tests;

public class CsvContentParserTests
{
    private readonly CsvContentParser _parser = new();

    [Fact]
    public void Parse_ReturnsOneRecordPerDataLine()
    {
        var csv = "name,age\nAlice,30\nBob,25";

        var result = _parser.Parse(csv);

        Assert.Equal(2, result.Count);
        var records = Assert.IsType<List<Dictionary<string, string>>>(result.Data);
        Assert.Equal("Alice", records[0]["name"]);
        Assert.Equal("30", records[0]["age"]);
        Assert.Equal("Bob", records[1]["name"]);
    }

    [Fact]
    public void Parse_HandlesQuotedFieldsWithEmbeddedCommas()
    {
        var csv = "name,city\n\"Doe, John\",\"New York\"";

        var result = _parser.Parse(csv);

        var records = Assert.IsType<List<Dictionary<string, string>>>(result.Data);
        Assert.Equal("Doe, John", records[0]["name"]);
        Assert.Equal("New York", records[0]["city"]);
    }

    [Fact]
    public void Parse_EmptyContent_ReturnsZeroCount()
    {
        var result = _parser.Parse(string.Empty);

        Assert.Equal(0, result.Count);
    }
}
