namespace DotnetApi.Options;

public sealed class AiServiceOptions
{
    public string BaseUrl { get; set; } = "http://localhost:8000";
    public string ApiKey { get; set; } = "dev-secret-key";
    public int TimeoutSeconds { get; set; } = 10;
}
