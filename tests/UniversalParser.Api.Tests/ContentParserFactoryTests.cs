using UniversalParser.Api.Models;
using UniversalParser.Api.Services;
using Xunit;

namespace UniversalParser.Api.Tests;

public class ContentParserFactoryTests
{
    private readonly ContentParserFactory _factory = new();

    [Theory]
    [InlineData(ContentType.CSV, typeof(CsvContentParser))]
    [InlineData(ContentType.INTERNAL_JSON, typeof(JsonContentParser))]
    public void GetParser_ReturnsExpectedImplementation(ContentType type, Type expected)
    {
        var parser = _factory.GetParser(type);

        Assert.IsType(expected, parser);
    }

    [Fact]
    public void GetParser_UnsupportedType_Throws()
    {
        var unsupported = (ContentType)999;

        Assert.Throws<NotSupportedException>(() => _factory.GetParser(unsupported));
    }
}
