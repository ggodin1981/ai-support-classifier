namespace DotnetApi.Models;

public sealed class SupportClassificationResult
{
    public string Message { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public double Confidence { get; set; }
    public string AssignedTeam { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
