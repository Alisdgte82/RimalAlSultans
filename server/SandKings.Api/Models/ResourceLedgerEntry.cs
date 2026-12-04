namespace SandKings.Api.Models;

public sealed class ResourceLedgerEntry
{
    public Guid Id { get; set; }
    public Guid OperationId { get; set; }
    public Guid PlayerId { get; set; }
    public ResourceId ResourceId { get; set; }
    public long BeforeBalance { get; set; }
    public long Delta { get; set; }
    public long AfterBalance { get; set; }
    public string ReasonCode { get; set; } = string.Empty;
    public Guid? SourceEntityId { get; set; }
    public Guid? CorrelationId { get; set; }
    public DateTimeOffset OccurredAtUtc { get; set; }
}
