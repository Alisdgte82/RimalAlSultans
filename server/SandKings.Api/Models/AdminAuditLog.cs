namespace SandKings.Api.Models;

public sealed class AdminAuditLog
{
    public Guid Id { get; set; }
    public Guid AdminId { get; set; }
    public string Role { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string TargetType { get; set; } = string.Empty;
    public string TargetId { get; set; } = string.Empty;
    public string? BeforeJson { get; set; }
    public string? AfterJson { get; set; }
    public string Reason { get; set; } = string.Empty;
    public Guid OperationId { get; set; }
    public DateTimeOffset OccurredAtUtc { get; set; }
}
