namespace SandKings.Api.Core.Data;

public interface IContentSchemaValidator
{
    IReadOnlyList<string> Validate(string json);
}
