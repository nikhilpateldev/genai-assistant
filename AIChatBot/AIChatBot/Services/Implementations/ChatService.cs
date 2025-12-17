using AIChatBot.DB;
using AIChatBot.Models;
using AIChatBot.Services.Abstractions;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Text.RegularExpressions;

namespace AIChatBot.Services.Implementations;

public class ChatService : IChatService
{
    private readonly IOllamaService _ollama;
    private readonly MyDbContext _db;

    public ChatService(IOllamaService ollama, MyDbContext db)
    {
        _ollama = ollama;
        _db = db;
    }

    public async Task<string> ProcessAsync(string message)
    {
        var intent = await DetectIntentAsync(message);

        if (intent.Ids == null || !intent.Ids.Any())
            intent.Ids = ExtractIdsFallback(message);

        return intent.Intent switch
        {
            "greeting" => await HandleGreetingAsync(),
            "status_check" when intent.Ids.Any() => await HandleStatusCheckAsync(message, intent),
            _ => await HandleDefaultAsync(message)
        };
    }

    private async Task<IntentResult> DetectIntentAsync(string message)
    {
        var intentJson = await _ollama.AskAsync($@"
        Classify this user message: '{message}'.

        Return only valid JSON, no explanation, no markdown.

        Schema:
        {{
          ""intent"": ""status_check | faq | greeting | other"",
          ""ids"": [
            {{ ""type"": ""tenant|application"", ""value"": ""<number only>"" }}
          ]
        }}

        Rules:
        - If the user mentions anything containing the word 'tenant', normalize to type = ""tenant"".
        - If it's an application ID, use type = ""application"".
        - Always extract only numeric digits.
        - If multiple IDs exist, return multiple objects.
        - If no IDs exist, return an empty array.
        - Do not include extra text.
        ");

        return JsonConvert.DeserializeObject<IntentResult>(intentJson)
               ?? new IntentResult();
    }
    private async Task<string> HandleStatusCheckAsync(string message, IntentResult intent)
    {
        var tenantIds = intent.Ids
            .Where(i => i.Type == "tenant")
            .Select(i => i.Value)
            .ToList();

        var appIds = intent.Ids
            .Where(i => i.Type == "application")
            .Select(i => i.Value)
            .ToList();

        var tenantResults = await _db.Tenant
            .Where(t => tenantIds.Contains(t.TenantId.ToString()))
            .Select(t => $"Tenant {t.TenantId}: {t.Status}")
            .ToListAsync();

        var appResults = await _db.Application
            .Where(a => appIds.Contains(a.ApplicationId.ToString()))
            .Select(a => $"Application {a.ApplicationId}: {a.Status}")
            .ToListAsync();

        var dbAnswer = tenantResults.Concat(appResults).Any()
            ? string.Join("\n", tenantResults.Concat(appResults))
            : "No matching tenants or applications found.";

        return await _ollama.AskAsync(
            $"User asked: '{message}'. Database results:\n{dbAnswer}\n" +
            "Reply politely as Unified Insurance Ltd help bot."
        );
    }

    private Task<string> HandleGreetingAsync()
         => _ollama.AskAsync(
             "Reply politely as Unified Insurance Ltd help bot. Welcome the user."
         );


    private Task<string> HandleDefaultAsync(string message)
        => _ollama.AskAsync(
            $"User said: '{message}'. You are Unified Insurance help bot."
        );

    private static List<IdEntity> ExtractIdsFallback(string text)
    {
        var ids = new List<IdEntity>();

        foreach (Match m in Regex.Matches(text, @"\b\d{1,10}\b"))
            ids.Add(new IdEntity { Type = "tenant", Value = m.Value });

        return ids;
    }
}