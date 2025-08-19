using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace SemanticKernel;

public class KernelService
{
    private readonly Kernel _kernel;
    private readonly KernelFunction _kernelFunction;

    public KernelService(
        IOptions<OpenAIOptions> options)
    {
        var openAIOptions = options.Value;

        _kernel = Kernel.CreateBuilder()
            .AddOpenAIChatCompletion(
                modelId: openAIOptions.ModelId,
                apiKey: openAIOptions.ApiKey)
            .Build();

        _kernel.Plugins.AddFromType<LightPlugin>("Lights");

        var prompt = @"Resuma este texto em no máximo três frases: {{$INPUT}}";
        var settings = new PromptExecutionSettings { FunctionChoiceBehavior = FunctionChoiceBehavior.Auto() };
        _kernelFunction = _kernel.CreateFunctionFromPrompt(
            promptTemplate: prompt,
            executionSettings: settings,
            functionName: "summarize_text");
    }

    public async Task<string> InvokeAsync(string message, CancellationToken cancellationToken)
    {
        var result = await _kernel
            .InvokeAsync(
                _kernelFunction,
                new() { ["INPUT"] = message },
                cancellationToken);

        return result.ToString();
    }

    public IChatCompletionService GetChatCompletionService()
        => _kernel.Services.GetRequiredService<IChatCompletionService>();

    public Kernel GetKernel()
        => _kernel;
}