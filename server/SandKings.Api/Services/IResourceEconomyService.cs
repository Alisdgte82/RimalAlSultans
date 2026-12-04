using SandKings.Api.Models;

namespace SandKings.Api.Services;

public interface IResourceEconomyService
{
    Task<ResourceOperationResult> ApplyMutationAsync(
        Guid playerId,
        ResourceMutationRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ResourceLedgerEntry>> GetLedgerAsync(
        Guid playerId,
        CancellationToken cancellationToken = default);
}
