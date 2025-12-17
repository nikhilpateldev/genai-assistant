namespace AIChatBot.Services.Abstractions;

public interface IChatService
{
    Task<string> ProcessAsync(string message);
}