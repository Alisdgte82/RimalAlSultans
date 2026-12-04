namespace SandKings.Api.Models;

public sealed record EventCreateRequest(
    string ContentId,
    int SchemaVersion,
    int ContentVersion,
    DateTimeOffset StartsAtUtc,
    DateTimeOffset EndsAtUtc,
    string TimeZoneId = "UTC");
