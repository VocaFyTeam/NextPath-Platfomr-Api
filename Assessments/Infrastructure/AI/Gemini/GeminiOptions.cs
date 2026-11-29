namespace VocaFy.NextPath.Platform.Assessments.Infrastructure.AI.Gemini;


public class GeminiOptions
{
    public const string SectionName = "Gemini";

    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "gemini-3.5-flash-lite";
    public string BaseUrl { get; set; } = "https://generativelanguage.googleapis.com/v1beta/";
    public int TimeoutSeconds { get; set; } = 30;

    public int MaxTransportRetries { get; set; } = 2;

    public int RetryBaseDelayMilliseconds { get; set; } = 1000;

    public int MaxRetryDelayMilliseconds { get; set; } = 10000;

    public double Temperature { get; set; } = 0.9;
    public int MaxOutputTokens { get; set; } = 8192;

    public bool IsConfigured => !string.IsNullOrWhiteSpace(ApiKey) && !string.IsNullOrWhiteSpace(Model);
}
