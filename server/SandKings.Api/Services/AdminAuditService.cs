using Microsoft.EntityFrameworkCore;
using SandKings.Api.Data;
using SandKings.Api.Models;

namespace SandKings.Api.Services;

public sealed class AdminAuditService(SandKingsDbContext db) : IAdminAuditService
{
    private static readonly HashSet<string> AllowedRoles = new(StringComparer.Ordinal)
    {
        "superadmin",
        "content_admin",
        "operator",
        "auditor"
    };

    public async Task<AdminAuditLog?> RecordAsync(
        AdminChangeRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.OperationId == Guid.Empty || string.IsNullOrWhiteSpace(request.Reason))
            return null;
        if (!AllowedRoles.Contains(request.Role))
            return null;

        var existing = await db.AdminAuditLogs
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.OperationId == request.OperationId, cancellationToken);
        if (existing is not null)
            return existing;

        var audit = new AdminAuditLog
        {
            Id = Guid.NewGuid(),
            AdminId = request.AdminId,
            Role = request.Role,
            Action = request.Action,
            TargetType = request.TargetType,
            TargetId = request.TargetId,
            BeforeJson = request.BeforeJson,
            AfterJson = request.AfterJson,
            Reason = request.Reason,
            OperationId = request.OperationId,
            OccurredAtUtc = DateTimeOffset.UtcNow
        };

        db.AdminAuditLogs.Add(audit);
        await db.SaveChangesAsync(cancellationToken);
        return audit;
    }

    public async Task<ArchiveRecord> ArchiveAsync(
        string aggregateType,
        string aggregateId,
        int schemaVersion,
        string snapshotJson,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(aggregateType) ||
            string.IsNullOrWhiteSpace(aggregateId) ||
            string.IsNullOrWhiteSpace(snapshotJson))
            throw new ArgumentException("Archive aggregate and snapshot are required.");

        var existing = await db.ArchiveRecords
            .FirstOrDefaultAsync(item => item.AggregateType == aggregateType && item.AggregateId == aggregateId,
                cancellationToken);
        if (existing is not null)
            return existing;

        var archive = new ArchiveRecord
        {
            Id = Guid.NewGuid(),
            AggregateType = aggregateType,
            AggregateId = aggregateId,
            SchemaVersion = schemaVersion,
            SnapshotJson = snapshotJson,
            ArchivedAtUtc = DateTimeOffset.UtcNow
        };

        db.ArchiveRecords.Add(archive);
        await db.SaveChangesAsync(cancellationToken);
        return archive;
    }
}
