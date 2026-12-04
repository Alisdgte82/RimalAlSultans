namespace SandKings.Api.Models;

public sealed record AdminChangeRequest(
    Guid AdminId,
    string Role,
    string Action,
    string TargetType,
    string TargetId,
    string? BeforeJson,
    string? AfterJson,
    string Reason,
    Guid OperationId);
