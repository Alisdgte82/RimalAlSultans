namespace SandKings.Api.Models;

public sealed record StatSource(string SourceId, string StatId, long FlatValue, double RelativeValue, int Priority);
