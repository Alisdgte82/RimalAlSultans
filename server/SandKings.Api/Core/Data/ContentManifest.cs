namespace SandKings.Api.Core.Data;

public sealed record ContentManifest(
    string ContentVersion,
    IReadOnlyList<ContentManifestEntry> Entries);

public sealed record ContentManifestEntry(
    string Id,
    int SchemaVersion,
    string File,
    bool Required);
