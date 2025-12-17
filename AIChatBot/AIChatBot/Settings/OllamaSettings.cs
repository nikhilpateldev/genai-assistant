namespace AIChatBot.Settings
{
    public class OllamaSettings
    {
        public const string SectionName = "Ollama";

        public string BaseUrl { get; set; } = string.Empty;
        public string Model { get; set; } = "llama3";
    }
}
