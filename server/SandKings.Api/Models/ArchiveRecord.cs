namespace SandKings.Api.Models;

public sealed class ArchiveRecord
{
    public Guid Id { get; set; }
    public string AggregateType { get; set; } = string.Empty;
    public string AggregateId { get; set; } = string.Empty;
    public int SchemaVersion { get; set; }
    public string SnapshotJson { get; set; } = string.Empty;
    public DateTimeOffset ArchivedAtUtc { get; set; }
}
