using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;
using GlamApp.Services.Interfaces;

namespace GlamApp.Services;

public class AIService : IAIService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<AIService> _logger;

    public AIService(IHttpClientFactory httpClientFactory, ILogger<AIService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<AIResult> GenerateAsync(string instruction, CancellationToken cancellationToken = default)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            var client = _httpClientFactory.CreateClient("Ollama");

            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(TimeSpan.FromSeconds(30));

            var body = new { model = "llama3.2", prompt = instruction, stream = false };
            var response = await client.PostAsJsonAsync("/api/generate", body, cts.Token);
            var raw = await response.Content.ReadAsStringAsync(cts.Token);

            sw.Stop();

            var doc = JsonDocument.Parse(raw);
            var text = doc.RootElement.GetProperty("response").GetString() ?? string.Empty;

            return new AIResult { Success = true, Response = text, ElapsedMs = sw.ElapsedMilliseconds };
        }
        catch (Exception ex) when (
            ex is HttpRequestException or
            TaskCanceledException or
            OperationCanceledException or
            JsonException)
        {
            sw.Stop();
            _logger.LogWarning(ex, "Servicio de IA no disponible.");
            return new AIResult
            {
                Success = false,
                Error = "El servicio de inteligencia artificial no está disponible en este momento.",
                ElapsedMs = sw.ElapsedMilliseconds
            };
        }
    }
}
