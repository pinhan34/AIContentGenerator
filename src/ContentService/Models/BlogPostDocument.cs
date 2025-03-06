using Newtonsoft.Json;

namespace ContentService.Models;

public class BlogPostDocument
{
    [JsonProperty("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [JsonProperty("content")]
    public string Content { get; set; } = string.Empty;

    [JsonProperty("topic")]
    public string Topic { get; set; } = string.Empty; //partition key

    [JsonProperty("promptHash")]
    public int PromptHash { get; set; }

    [JsonProperty("keywords")]
    public string? Keywords { get; set; }

    [JsonProperty("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

} 