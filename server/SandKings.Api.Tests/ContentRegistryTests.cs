using SandKings.Api.Core.Data;

namespace SandKings.Api.Tests;

public class ContentRegistryTests
{
    [Fact]
    public void ANewDefinitionCanBeRegisteredWithoutChangingRegistry()
    {
        var registry = new ContentRegistry();
        var definition = new TestResourceDefinition("resource.test_token", 1);

        registry.Register(definition);

        Assert.True(registry.TryGet("resource.test_token", out var found));
        Assert.Same(definition, found);
    }

    [Fact]
    public void DuplicateDefinitionIdsAreRejected()
    {
        var registry = new ContentRegistry();
        registry.Register(new TestResourceDefinition("resource.same", 1));

        var duplicate = () => registry.Register(new TestResourceDefinition("resource.same", 2));

        Assert.Throws<InvalidOperationException>(duplicate);
    }
}
