namespace SandKings.Api.Core.Data;

public interface IContentLoader
{
    ContentLoadResult Load(string rootPath);
}
