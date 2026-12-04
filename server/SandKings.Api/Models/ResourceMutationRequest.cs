namespace SandKings.Api.Models;

public sealed record ResourceMutationRequest(
    Guid OperationId,
    ResourceId ResourceId,
    long Delta,
    string ReasonCode,
    Guid? SourceEntityId,
    Guid? CorrelationId);
