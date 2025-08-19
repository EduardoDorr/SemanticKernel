using Microsoft.SemanticKernel.ChatCompletion;

namespace SemanticKernel;

public class ChatHistoryService
{
    private readonly ChatHistoryTruncationReducer _reducer = new(10);
    private ChatHistory _chatHistory;

    public ChatHistoryService()
    {
        _chatHistory = new ChatHistory();
    }

    public async Task<ChatHistory> GetHistory()
    {
        var reducedMessages = await _reducer
            .ReduceAsync(_chatHistory);

        if (reducedMessages is not null)
            _chatHistory = new(reducedMessages);

        return _chatHistory;
    }
}