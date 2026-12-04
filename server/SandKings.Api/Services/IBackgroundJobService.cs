using SandKings.Api.Models;

namespace SandKings.Api.Services;

public interface IBackgroundJobService
{
    Task<BackgroundJob> EnqueueAsync(BackgroundJobCreateRequest request, CancellationToken cancellationToken = default);
    Task<BackgroundJob?> ClaimNextAsync(string leaseOwner, TimeSpan leaseDuration, CancellationToken cancellationToken = default);
    Task CompleteAsync(Guid jobId, string leaseOwner, CancellationToken cancellationToken = default);
    Task ReleaseAsync(Guid jobId, string leaseOwner, bool retry, CancellationToken cancellationToken = default);
}
