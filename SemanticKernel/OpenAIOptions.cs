namespace SemanticKernel;

public class OpenAIOptions
{
    public const string Name = "OpenAI";

    public required string ModelId { get; init; }
    public required string ApiKey { get; init; }
}