using SandKings.Api.Models;

namespace SandKings.Api.Services;

public interface IAdminAuditService
{
    Task<AdminAuditLog?> RecordAsync(AdminChangeRequest request, CancellationToken cancellationToken = default);
    Task<ArchiveRecord> ArchiveAsync(string aggregateType, string aggregateId, int schemaVersion, string snapshotJson, CancellationToken cancellationToken = default);
}
