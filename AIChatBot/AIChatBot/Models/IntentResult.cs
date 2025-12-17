using Newtonsoft.Json;

namespace AIChatBot.Models;

public class IntentResult
{
    [JsonProperty("intent")]
    public string Intent { get; set; } = "other";

    [JsonProperty("ids")]
    public List<IdEntity>? Ids { get; set; }
}