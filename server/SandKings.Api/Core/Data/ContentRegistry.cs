namespace SandKings.Api.Core.Data;

public sealed class ContentRegistry
{
    private readonly Dictionary<string, IContentDefinition> _definitions = new(StringComparer.Ordinal);

    public IReadOnlyCollection<IContentDefinition> Definitions => _definitions.Values;

    public void Register(IContentDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        if (string.IsNullOrWhiteSpace(definition.Id))
            throw new ArgumentException("Content id is required.", nameof(definition));

        if (!_definitions.TryAdd(definition.Id, definition))
            throw new InvalidOperationException($"Duplicate content id: {definition.Id}");
    }

    public bool TryGet(string id, out IContentDefinition? definition)
        => _definitions.TryGetValue(id, out definition);
}
