using System.Text.Json;

namespace SandKings.Api.Core.Data;

public sealed class JsonContentLoader(IContentSchemaValidator validator) : IContentLoader
{
    public ContentLoadResult Load(string rootPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rootPath);

        var manifestPath = Path.Combine(rootPath, "manifest.json");
        var errors = new List<string>();
        var definitions = new List<IContentDefinition>();

        if (!File.Exists(manifestPath))
            return new ContentLoadResult(false, "unknown", [], [$"Missing manifest: {manifestPath}"]);

        ContentManifest manifest;
        try
        {
            manifest = JsonSerializer.Deserialize<ContentManifest>(File.ReadAllText(manifestPath),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? throw new JsonException("Manifest is null.");
        }
        catch (Exception exception) when (exception is JsonException or IOException)
        {
            return new ContentLoadResult(false, "unknown", [], [$"Invalid manifest: {exception.Message}"]);
        }

        var registry = new ContentRegistry();

        foreach (var entry in manifest.Entries)
        {
            var filePath = Path.Combine(rootPath, entry.File);
            if (!File.Exists(filePath))
            {
                if (entry.Required)
                    errors.Add($"Missing required content file: {entry.File}");
                continue;
            }

            var json = File.ReadAllText(filePath);
            var validationErrors = validator.Validate(json);
            if (validationErrors.Count > 0)
            {
                errors.AddRange(validationErrors.Select(error => $"{entry.File}: {error}"));
                continue;
            }

            try
            {
                using var document = JsonDocument.Parse(json);
                var root = document.RootElement;
                var id = root.GetProperty("id").GetString()!;
                var schemaVersion = root.GetProperty("schemaVersion").GetInt32();

                if (!string.Equals(entry.Id, id, StringComparison.Ordinal))
                {
                    errors.Add($"Manifest id mismatch for {entry.File}: {entry.Id} != {id}");
                    continue;
                }

                if (entry.SchemaVersion != schemaVersion)
                {
                    errors.Add($"Schema version mismatch for {entry.File}: {entry.SchemaVersion} != {schemaVersion}");
                    continue;
                }

                registry.Register(new JsonContentDefinition(id, schemaVersion, json));
                definitions.Add(new JsonContentDefinition(id, schemaVersion, json));
            }
            catch (Exception exception) when (exception is JsonException or InvalidOperationException)
            {
                errors.Add($"Cannot load {entry.File}: {exception.Message}");
            }
        }

        return new ContentLoadResult(errors.Count == 0, manifest.ContentVersion, definitions, errors);
    }
}
