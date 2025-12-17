using AIChatBot.Services.Abstractions;
using AIChatBot.Settings;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;

namespace AIChatBot.Services.Implementations;

public class OllamaService : IOllamaService
{
    private readonly HttpClient _http;
    private readonly OllamaSettings _ollamaSettings;
    public OllamaService(HttpClient http, IOptions<OllamaSettings> ollamaSettings)
    {
        _http = http;
        _ollamaSettings = ollamaSettings.Value;
    }

    public async Task<string> AskAsync(string prompt)
    {
        var payload = new
        {
            model = _ollamaSettings.Model,
            prompt,
            stream = false
        };

        var res = await _http.PostAsync(
            "api/generate",
            new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json"));

        res.EnsureSuccessStatusCode();

        using var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return doc.RootElement.GetProperty("response").GetString()!;
    }
}