namespace SandKings.Api.Core.Data;

public sealed record ContentLoadResult(
    bool Success,
    string ContentVersion,
    IReadOnlyList<IContentDefinition> Definitions,
    IReadOnlyList<string> Errors);
