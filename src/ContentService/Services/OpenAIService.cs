using System.Text;
using System.Text.Json;
using ContentService.Services;
public class OpenAIService : IOpenAIService
{
    private readonly HttpClient _httpClient;
    private readonly OpenAIOptions _options;

    public OpenAIService(OpenAIOptions options)
    {
        _options = options;
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://api.openai.com/v1/")
        };
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_options.ApiKey}");
    }

    public async Task<string> GenerateContentAsync(string prompt)
    {
        var requestBody = new
        {
            model = _options.Model,
            messages = new[]
            {
                new { role = "user", content = prompt }
            },
            max_tokens = _options.MaxTokens,
            temperature = _options.Temperature
        };

        var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("chat/completions", content);

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception($"OpenAI API error: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}");
        }

        var responseData = await response.Content.ReadAsStringAsync();
        using var jsonDoc = JsonDocument.Parse(responseData);
        return jsonDoc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? string.Empty;
    }

    public async Task<string> GenerateSEOKeywordsAsync(string content)
    {
        var prompt = $"Extract SEO-friendly keywords from this text:\n{content}";
        return await GenerateContentAsync(prompt);
    }

}
