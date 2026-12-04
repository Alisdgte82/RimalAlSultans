using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.InMemory;
using SandKings.Api.Data;
using SandKings.Api.Models;
using SandKings.Api.Services;

namespace SandKings.Api.Tests;

public class AdminAuditServiceTests
{
    private static async Task<(SandKingsDbContext Db, AdminAuditService Service)> CreateFixtureAsync()
    {
        var options = new DbContextOptionsBuilder<SandKingsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(warnings => warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        var db = new SandKingsDbContext(options);
        await Task.CompletedTask;
        return (db, new AdminAuditService(db));
    }

    [Fact]
    public async Task InvalidRoleIsRejected()
    {
        var (db, service) = await CreateFixtureAsync();
        var audit = await service.RecordAsync(new AdminChangeRequest(
            Guid.NewGuid(), "unknown", "update", "resource", "gold", null, "{}", "test", Guid.NewGuid()));

        Assert.Null(audit);
        Assert.Equal(0, await db.AdminAuditLogs.CountAsync());
        await db.DisposeAsync();
    }

    [Fact]
    public async Task RepeatedOperationCreatesNoDuplicateAudit()
    {
        var (db, service) = await CreateFixtureAsync();
        var operationId = Guid.NewGuid();
        var request = new AdminChangeRequest(
            Guid.NewGuid(), "content_admin", "update", "event", "event.1", "{}", "{}", "test", operationId);

        var first = await service.RecordAsync(request);
        var repeated = await service.RecordAsync(request);

        Assert.NotNull(first);
        Assert.NotNull(repeated);
        Assert.Equal(first.Id, repeated.Id);
        Assert.Equal(1, await db.AdminAuditLogs.CountAsync());
        await db.DisposeAsync();
    }

    [Fact]
    public async Task ArchiveIsIdempotentPerAggregate()
    {
        var (db, service) = await CreateFixtureAsync();

        var first = await service.ArchiveAsync("event", "event.1", 1, "{\"status\":\"closed\"}");
        var repeated = await service.ArchiveAsync("event", "event.1", 1, "{\"status\":\"closed\"}");

        Assert.Equal(first.Id, repeated.Id);
        Assert.Equal(1, await db.ArchiveRecords.CountAsync());
        await db.DisposeAsync();
    }
}
