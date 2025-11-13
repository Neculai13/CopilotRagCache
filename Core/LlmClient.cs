using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace CopilotRagCache.Core;

public class LlmClient
{
    private readonly HttpClient _http;
    private readonly string _apiKey;
    private readonly string _model;

    public LlmClient(string apiKey, string model = "gpt-4o-mini")
    {
        _apiKey = apiKey;
        _model = model;
        _http = new HttpClient();
        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
    }

    public async Task<string> GenerateAsync(string systemPrompt, string userPrompt)
    {
        var payload = new
        {
            model = _model,
            messages = new[] {
            new { role = "system", content = systemPrompt },
            new { role = "user", content = userPrompt }
        },
            temperature = 0.3,
            max_tokens = 800
        };

        for (var attempt = 0; attempt < 3; attempt++)
        {
            var resp = await _http.PostAsJsonAsync("https://api.openai.com/v1/chat/completions", payload);
            if ((int)resp.StatusCode == 429 && attempt < 2)
            {
                await Task.Delay((int)Math.Pow(2, attempt) * 500);
                continue;
            }
            resp.EnsureSuccessStatusCode();
            using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
            return doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() ?? string.Empty;
        }
        return string.Empty;
    }

}
