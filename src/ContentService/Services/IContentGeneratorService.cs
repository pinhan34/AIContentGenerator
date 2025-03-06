using ContentService.Models;

namespace ContentService.Services;

public interface IContentGeneratorService
{
    Task SendContentMessageAsync(object content);

    Task<string> GenerateContentAsync(RequestModel request);
} 