using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Acelab.Api.Models;

namespace Acelab.Api.Services
{
    public class IntentClassifierService
    {
        private readonly HttpClient _httpClient;
        private readonly string _model;
        private readonly string _promptPath;

        public IntentClassifierService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _model = configuration.GetSection("Ollama")["Model"] ?? "llama3:instruct";
            _promptPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "llm", "prompts", "intent-classifier.md");
        }

        public async Task<IntentResult> ClassifyAsync(string query, CancellationToken ct = default)
        {
            string systemPrompt = await File.ReadAllTextAsync(_promptPath, ct);

            var request = new
            {
                model = _model,
                messages = new object[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = $"User query: \"{query}\"" }
                }
            };

            using var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
            using var resp = await _httpClient.PostAsync("/v1/chat/completions", content, ct);
            resp.EnsureSuccessStatusCode();
            var json = await resp.Content.ReadAsStringAsync(ct);

            // Expecting strict JSON in the assistant message content
            using var doc = JsonDocument.Parse(json);
            var choices = doc.RootElement.GetProperty("choices");
            if (choices.GetArrayLength() == 0)
                return new IntentResult();

            var message = choices[0].GetProperty("message");
            var contentText = message.GetProperty("content").GetString() ?? "{}";

            var intent = JsonSerializer.Deserialize<IntentResult>(contentText, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new IntentResult();

            return intent;
        }
    }
}
