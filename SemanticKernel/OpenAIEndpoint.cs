using Microsoft.SemanticKernel;

namespace SemanticKernel;

public static class OpenAIEndpoint
{
    private const string ROUTE = "/api/openai";

    public static WebApplication MapOpenAIEndpoint(this WebApplication app)
    {
        var group = app.MapGroup(ROUTE)
            .WithTags("OpenAI");

        group.MapPost("/summarize", async (
            ChatRequest request,
            OpenAIService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service
                .SummarizeAsync(
                    request.message,
                    cancellationToken);

            return Results.Ok(result);
        })
        .Produces<ChatResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status500InternalServerError);

        group.MapPost("/chat-with-light", async (
            ChatRequest request,
            OpenAIService service,
            CancellationToken cancellationToken) =>
        {
            var result = await service
                .ChatAsync(
                    request.message,
                    cancellationToken);

            return Results.Ok(result);
        })
        .Produces<ChatMessageContent>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status500InternalServerError);

        return app;
    }
}

public sealed record ChatRequest(string message);
public sealed record ChatResponse(string message);