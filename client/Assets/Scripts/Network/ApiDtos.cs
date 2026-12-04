using System;

[Serializable]
public sealed class CreatePlayerRequest
{
    public string displayName;
}

[Serializable]
public sealed class PlayerProfileDto
{
    public string id;
    public string displayName;
    public string createdAtUtc;
    public string updatedAtUtc;
}

[Serializable]
public sealed class HealthDto
{
    public string status;
}
