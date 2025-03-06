namespace ContentService.Models;

public class RequestModel
{
    public string Prompt { get; set; } = string.Empty;
    public int MaxTokens { get; set; } = 100;
    public float Temperature { get; set; } = 0.7f;
    public string? Topic { get; set; }
    public string? Keywords { get; set; }
    //public string? Tone { get; set; }
    //public string? Language { get; set; }
    //public string? Format { get; set; }
    
} 
