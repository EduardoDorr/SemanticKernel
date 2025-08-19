
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace SemanticKernel;

public class OpenAIService
{
    private readonly ILogger<OpenAIService> _logger;
    private readonly ChatHistoryService _chatHistoryService;
    private readonly KernelService _kernelService;

    public OpenAIService(
        ILogger<OpenAIService> logger,
        ChatHistoryService chatHistoryService,
        KernelService kernelService)
    {
        _logger = logger;
        _chatHistoryService = chatHistoryService;
        _kernelService = kernelService;
    }

    public async Task<ChatResponse> SummarizeAsync(string input, CancellationToken cancellationToken)
    {
        var chat = await _chatHistoryService.GetHistory();

        chat.AddUserMessage(input);

        var result = await _kernelService.InvokeAsync(input, cancellationToken);

        chat.AddSystemMessage(result);

        return new(result);
    }

    public async Task<ChatMessageContent?> ChatAsync(string message, CancellationToken cancellationToken)
    {
        var history = await _chatHistoryService.GetHistory();
        var kernel = _kernelService.GetKernel();
        var chatService = _kernelService.GetChatCompletionService();

        history.AddUserMessage(message);

        var openAIPromptExecutionSettings =
            new PromptExecutionSettings()
            {
                FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
            };

        var result = await chatService
            .GetChatMessageContentAsync(
                history,
                executionSettings: openAIPromptExecutionSettings,
                kernel: kernel);

        history.AddMessage(result.Role, result.Content ?? string.Empty);

        return result;
    }
}