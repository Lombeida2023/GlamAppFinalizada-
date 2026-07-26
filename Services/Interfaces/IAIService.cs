namespace GlamApp.Services.Interfaces;

public class AIResult
{
    public bool Success { get; set; }
    public string Response { get; set; } = string.Empty;
    public string? Error { get; set; }
    public long ElapsedMs { get; set; }
}

public interface IAIService
{
    Task<AIResult> GenerateAsync(string instruction, CancellationToken cancellationToken = default);
}
