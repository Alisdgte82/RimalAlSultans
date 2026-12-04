using System.Text.Json;

namespace SandKings.Api.Core.Data;

public sealed class SimpleContentSchemaValidator : IContentSchemaValidator
{
    public IReadOnlyList<string> Validate(string json)
    {
        var errors = new List<string>();

        try
        {
            using var document = JsonDocument.Parse(json);
            if (document.RootElement.ValueKind != JsonValueKind.Object)
                errors.Add("Root must be a JSON object.");

            if (document.RootElement.TryGetProperty("id", out var id) &&
                (id.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(id.GetString())))
                errors.Add("id must be a non-empty string.");
            else if (!document.RootElement.TryGetProperty("id", out _))
                errors.Add("Missing required property: id.");

            if (!document.RootElement.TryGetProperty("schemaVersion", out var version) ||
                version.ValueKind != JsonValueKind.Number)
                errors.Add("Missing required numeric property: schemaVersion.");
        }
        catch (JsonException exception)
        {
            errors.Add($"Invalid JSON: {exception.Message}");
        }

        return errors;
    }
}
