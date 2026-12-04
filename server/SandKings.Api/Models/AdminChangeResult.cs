namespace SandKings.Api.Models;

public sealed record AdminChangeResult(bool Applied, string? Error, AdminAuditLog? Audit);
