# GenericParserOfDataTransmitted
[![CI](https://github.com/DeadRipper/GenericParserOfDataTransmitted/actions/workflows/ci.yml/badge.svg)](https://github.com/DeadRipper/GenericParserOfDataTransmitted/actions/workflows/ci.yml)

ASP.NET Core 10 Minimal API for parsing Base64-encoded CSV / internal-JSON payloads into a unified response format.

## Stack

- .NET 10 / C# 14
- ASP.NET Core Minimal APIs
- System.Text.Json (no external dependencies in the main project)
- xUnit — unit tests for the parsers

## Solution layout

```
UniversalParser.sln
src/
  UniversalParser.Api/
    Program.cs                     # DI registration + the endpoint itself
    Models/
      ContentType.cs                # enum: CSV, INTERNAL_JSON
      ParseContentRequest.cs        # request DTO { type, content }
      ParseContentResponse.cs       # response DTO (success / error)
    Services/
      IContentParser.cs             # parser contract
      IContentParserFactory.cs
      ContentParserFactory.cs       # resolves a parser by ContentType
      CsvContentParser.cs           # hand-written CSV parsing (no external libs)
      JsonContentParser.cs          # validation/deserialization via System.Text.Json
tests/
  UniversalParser.Api.Tests/        # unit tests (xUnit)
```

## Running locally

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```bash
git clone <REPOSITORY_URL>
cd UniversalParser

# restore dependencies and run the API
dotnet run --project src/UniversalParser.Api
```

By default the service starts on `http://localhost:5080` (see
`src/UniversalParser.Api/Properties/launchSettings.json`). You can override
the address/port with an environment variable:

```bash
ASPNETCORE_URLS=http://localhost:5000 dotnet run --project src/UniversalParser.Api
```

### Running tests

```bash
dotnet test
```

## API

### `POST /api/v1/parse-content`

**Headers:** `Content-Type: application/json`

**Request body:**

```json
{
  "type": "CSV",
  "content": "bmFtZSxhZ2UKQWxpY2UsMzAKQm9iLDI1"
}
```

- `type` — `"CSV"` or `"INTERNAL_JSON"`.
- `content` — the payload, Base64-encoded.

**Success response — `200 OK`:**

```json
{
  "status": "success",
  "count": 2,
  "data": [
    { "name": "Alice", "age": "30" },
    { "name": "Bob", "age": "25" }
  ]
}
```

- `status` — `"success"`.
- `count` — for CSV: the number of data rows (header excluded); for
  `INTERNAL_JSON`: the array length if the root is an array, otherwise `1`.
- `data` — the parsed data:
  - CSV → an array of objects `{ "column_header": "value" }`;
  - INTERNAL_JSON → the validated JSON as-is (object/array/…).

**Error response — `400 Bad Request`** (unsupported `type`, invalid Base64,
or invalid content for the selected type):

```json
{
  "status": "error",
  "message": "Content type 'XML' is not supported."
}
```

### curl examples

CSV:

```bash
CSV_B64=$(printf 'name,age\nAlice,30\nBob,25' | base64)

curl -X POST http://localhost:5080/api/v1/parse-content \
  -H "Content-Type: application/json" \
  -d "{\"type\":\"CSV\",\"content\":\"$CSV_B64\"}"
```

INTERNAL_JSON:

```bash
JSON_B64=$(printf '{"orderId":42,"items":["a","b","c"]}' | base64)

curl -X POST http://localhost:5080/api/v1/parse-content \
  -H "Content-Type: application/json" \
  -d "{\"type\":\"INTERNAL_JSON\",\"content\":\"$JSON_B64\"}"
```

Unsupported type (expect `400`):

```bash
curl -X POST http://localhost:5080/api/v1/parse-content \
  -H "Content-Type: application/json" \
  -d "{\"type\":\"XML\",\"content\":\"MQ==\"}"
```

## Design notes

- **Extensibility.** Adding a new format only requires implementing
  `IContentParser` and registering it in `ContentParserFactory` — the
  endpoint in `Program.cs` doesn't need to change.
- **Enum instead of raw strings.** `ContentType` is serialized/deserialized
  as a string (`JsonStringEnumConverter`), so an unknown `type` value (e.g.
  `"XML"`) is rejected by the framework at model-binding time with `400`,
  while known-but-unsupported enum values are caught explicitly in
  `ContentParserFactory`.
- **No external library for CSV.** Parsing is hand-written (with support for
  quoted fields, escaped `""` quotes, and commas inside fields) to avoid
  pulling in heavy dependencies for a small task; it can easily be swapped
  for `CsvHelper` by implementing the same `IContentParser` interface.
- **System.Text.Json for JSON.** Validation and parsing go through
  `JsonDocument`; malformed JSON raises a `JsonException`, which the endpoint
  turns into a `400 Bad Request` with a descriptive message.
- **Unified response shape.** Both success and error responses follow a
  predictable JSON structure (`ParseContentResponse` / `ParseErrorResponse`).