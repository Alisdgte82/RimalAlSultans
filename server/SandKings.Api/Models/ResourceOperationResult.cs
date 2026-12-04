namespace SandKings.Api.Models;

public sealed record ResourceOperationResult(
    Guid OperationId,
    bool Applied,
    string? Error,
    long Balance);
