using SandKings.Api.Core.Data;

namespace SandKings.Api.Tests;

public class ContentLoaderTests
{
    [Fact]
    public void ValidManifestLoadsJsonDefinition()
    {
        var root = Path.Combine(AppContext.BaseDirectory, "TestData", "content");
        var loader = new JsonContentLoader(new SimpleContentSchemaValidator());

        var result = loader.Load(root);

        Assert.True(result.Success);
        Assert.Equal("test-1", result.ContentVersion);
        Assert.Single(result.Definitions);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void MissingManifestReturnsLoadError()
    {
        var root = Path.Combine(AppContext.BaseDirectory, "TestData", "missing");
        var loader = new JsonContentLoader(new SimpleContentSchemaValidator());

        var result = loader.Load(root);

        Assert.False(result.Success);
        Assert.Contains(result.Errors, error => error.Contains("Missing manifest", StringComparison.Ordinal));
    }
}
