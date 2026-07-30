using System.Text;

namespace UniversalParser.Api.Services;

/// <summary>
/// Minimal, dependency-free CSV parser: first line = headers, comma-separated,
/// with basic support for double-quoted fields (including escaped "" quotes and
/// embedded commas). Good enough for well-formed CSV without embedded newlines.
/// </summary>
public class CsvContentParser : IContentParser
{
    public ParseResult Parse(string rawContent)
    {
        var lines = SplitLines(rawContent);

        if (lines.Count == 0)
        {
            return new ParseResult { Count = 0, Data = new List<Dictionary<string, string>>() };
        }

        var headers = SplitCsvLine(lines[0]);
        var records = new List<Dictionary<string, string>>();

        for (var i = 1; i < lines.Count; i++)
        {
            var values = SplitCsvLine(lines[i]);
            var record = new Dictionary<string, string>();

            for (var col = 0; col < headers.Count; col++)
            {
                var header = string.IsNullOrWhiteSpace(headers[col]) ? $"column_{col + 1}" : headers[col];
                record[header] = col < values.Count ? values[col] : string.Empty;
            }

            records.Add(record);
        }

        return new ParseResult
        {
            Count = records.Count,
            Data = records
        };
    }

    private static List<string> SplitLines(string content)
    {
        return content
            .Replace("\r\n", "\n")
            .Replace('\r', '\n')
            .Split('\n')
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .ToList();
    }

    private static List<string> SplitCsvLine(string line)
    {
        var fields = new List<string>();
        var current = new StringBuilder();
        var inQuotes = false;

        for (var i = 0; i < line.Length; i++)
        {
            var c = line[i];

            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    current.Append(c);
                }
            }
            else
            {
                if (c == '"')
                {
                    inQuotes = true;
                }
                else if (c == ',')
                {
                    fields.Add(current.ToString().Trim());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }
        }

        fields.Add(current.ToString().Trim());
        return fields;
    }
}
