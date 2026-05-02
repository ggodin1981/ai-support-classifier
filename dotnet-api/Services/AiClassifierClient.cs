using System.Net.Http.Json;
using DotnetApi.Models;
using DotnetApi.Options;
using Microsoft.Extensions.Options;

namespace DotnetApi.Services;

public sealed class AiClassifierClient
{
    private readonly HttpClient _httpClient;
    private readonly AiServiceOptions _options;
    private readonly ILogger<AiClassifierClient> _logger;

    public AiClassifierClient(HttpClient httpClient, IOptions<AiServiceOptions> options, ILogger<AiClassifierClient> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<AiPredictionResponse> PredictAsync(string text, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/predict")
        {
            Content = JsonContent.Create(new { text })
        };
        request.Headers.Add("x-api-key", _options.ApiKey);

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogWarning("AI service failed. StatusCode={StatusCode}, Error={Error}", response.StatusCode, error);
            response.EnsureSuccessStatusCode();
        }

        var result = await response.Content.ReadFromJsonAsync<AiPredictionResponse>(cancellationToken: cancellationToken);
        return result ?? throw new InvalidOperationException("AI service returned an empty response.");
    }
}
