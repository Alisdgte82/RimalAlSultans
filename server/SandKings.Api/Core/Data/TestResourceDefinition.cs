namespace SandKings.Api.Core.Data;

public sealed record TestResourceDefinition(string Id, int SchemaVersion) : IContentDefinition;
