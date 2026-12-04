namespace SandKings.Api.Models;

public sealed record BackgroundJobCreateRequest(
    string JobType,
    string IdempotencyKey,
    string PayloadJson,
    DateTimeOffset ScheduledAtUtc);
