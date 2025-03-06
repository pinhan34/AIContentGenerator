namespace ContentService.Services;

public interface IOpenAIService
{
    Task<string> GenerateContentAsync(string prompt);
    Task<string> GenerateSEOKeywordsAsync(string content);
} 