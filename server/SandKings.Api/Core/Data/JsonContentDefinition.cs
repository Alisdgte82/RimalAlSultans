namespace SandKings.Api.Core.Data;

public sealed record JsonContentDefinition(string Id, int SchemaVersion, string SourceJson) : IContentDefinition;
