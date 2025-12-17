namespace AIChatBot.Services.Abstractions;

public interface IOllamaService
{
    Task<string> AskAsync(string prompt);
}