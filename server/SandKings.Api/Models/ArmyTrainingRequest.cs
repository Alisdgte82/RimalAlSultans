namespace SandKings.Api.Models;

public sealed record ArmyTrainingRequest(Guid OperationId, string UnitDefinitionId, long Count);
