using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.OutboundServices;

namespace VocaFy.NextPath.Platform.Assessments.Infrastructure.AI.Gemini;


public class GeminiQuestionGenerator(
    HttpClient httpClient,
    IOptions<GeminiOptions> options,
    ILogger<GeminiQuestionGenerator> logger) : IQuestionGenerator
{
    private static readonly ConcurrentDictionary<string, bool> VerifiedModels = new();

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly GeminiOptions _options = options.Value;

    public async Task<QuestionGenerationResponse> GenerateAsync(QuestionGenerationRequest request,
        CancellationToken cancellationToken)
    {
        var text = await GenerateJsonAsync(GeminiPromptBuilder.BuildSystemInstruction(request.Blueprint),
            GeminiPromptBuilder.BuildUserPrompt(request), GeminiPromptBuilder.BuildResponseSchema(request.Blueprint),
            cancellationToken);
        return new QuestionGenerationResponse(text, _options.Model, GeminiPromptBuilder.PromptVersion);
    }

    public async Task<string> GenerateJsonAsync(string systemInstruction, string userPrompt, object responseSchema,
        CancellationToken cancellationToken)
    {
        if (!_options.IsConfigured)
            throw new QuestionGeneratorUnavailableException("gemini-not-configured");

        await EnsureModelAvailableAsync(cancellationToken);

        var body = new
        {
            systemInstruction = new { parts = new[] { new { text = systemInstruction } } },
            contents = new[]
            {
                new { role = "user", parts = new[] { new { text = userPrompt } } }
            },
            generationConfig = new
            {
                temperature = _options.Temperature,
                maxOutputTokens = _options.MaxOutputTokens,
                responseMimeType = "application/json",
                responseSchema
            }
        };

        using var response = await SendWithRetriesAsync(
            () => new HttpRequestMessage(HttpMethod.Post, $"models/{_options.Model}:generateContent")
            {
                Content = JsonContent.Create(body, options: JsonOptions)
            }, cancellationToken);

        var payload = await response.Content.ReadFromJsonAsync<GenerateContentResponse>(JsonOptions, cancellationToken);
        var candidate = payload?.Candidates?.FirstOrDefault();
        var text = string.Concat(candidate?.Content?.Parts?.Select(part => part.Text) ?? []);
        logger.LogInformation(
            "Gemini usage: model {Model}, finish {FinishReason}, prompt tokens {PromptTokens}, output tokens {OutputTokens}",
            payload?.ModelVersion ?? _options.Model, candidate?.FinishReason, payload?.UsageMetadata?.PromptTokenCount,
            payload?.UsageMetadata?.CandidatesTokenCount);
        return text;
    }

    private async Task EnsureModelAvailableAsync(CancellationToken cancellationToken)
    {
        if (VerifiedModels.ContainsKey(_options.Model)) return;
        using var response = await SendWithRetriesAsync(
            () => new HttpRequestMessage(HttpMethod.Get, $"models/{_options.Model}"), cancellationToken);
        VerifiedModels[_options.Model] = true;
        logger.LogInformation("Gemini model {Model} is available", _options.Model);
    }

    private async Task<HttpResponseMessage> SendWithRetriesAsync(Func<HttpRequestMessage> requestFactory,
        CancellationToken cancellationToken)
    {
        var maxAttempts = 1 + Math.Max(0, _options.MaxTransportRetries);
        for (var attempt = 1; ; attempt++)
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(_options.TimeoutSeconds));
            using var request = requestFactory();
            request.Headers.Add("x-goog-api-key", _options.ApiKey);

            HttpResponseMessage? response = null;
            string failure;
            try
            {
                response = await httpClient.SendAsync(request, timeout.Token);
                if (response.IsSuccessStatusCode) return response;
                failure = $"http-{(int)response.StatusCode}";
                if (!IsTransient(response.StatusCode))
                {
                    var notFound = response.StatusCode == HttpStatusCode.NotFound;
                    response.Dispose();
                    if (notFound)
                        logger.LogError("Gemini model {Model} was not found; check the model id in AI Studio",
                            _options.Model);
                    else
                        logger.LogError("Gemini rejected the request with {Status}", failure);
                    throw new QuestionGeneratorUnavailableException(
                        notFound ? "gemini-model-not-found" : $"gemini-{failure}");
                }
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                failure = "timeout";
            }
            catch (HttpRequestException exception)
            {
                failure = $"connection-error ({exception.HttpRequestError})";
            }

            var delay = RetryDelay(attempt, response);
            response?.Dispose();
            if (attempt >= maxAttempts)
            {
                logger.LogWarning("Gemini unavailable after {Attempts} attempts: {Failure}", attempt, failure);
                throw new QuestionGeneratorUnavailableException($"gemini-{failure}");
            }

            logger.LogWarning("Gemini attempt {Attempt}/{MaxAttempts} failed ({Failure}); retrying in {DelayMs} ms",
                attempt, maxAttempts, failure, (int)delay.TotalMilliseconds);
            await Task.Delay(delay, cancellationToken);
        }
    }

    private static bool IsTransient(HttpStatusCode status) =>
        status is HttpStatusCode.TooManyRequests or HttpStatusCode.ServiceUnavailable or
            HttpStatusCode.InternalServerError or HttpStatusCode.BadGateway or HttpStatusCode.GatewayTimeout;

    private TimeSpan RetryDelay(int attempt, HttpResponseMessage? response)
    {
        var exponential = _options.RetryBaseDelayMilliseconds * Math.Pow(2, attempt - 1);
        var jitter = _options.RetryBaseDelayMilliseconds > 0 ? Random.Shared.Next(0, _options.RetryBaseDelayMilliseconds / 4 + 1) : 0;
        var retryAfter = response?.Headers.RetryAfter?.Delta?.TotalMilliseconds ?? 0;
        return TimeSpan.FromMilliseconds(Math.Min(Math.Max(exponential + jitter, retryAfter),
            _options.MaxRetryDelayMilliseconds));
    }

    private sealed record GenerateContentResponse(
        List<Candidate>? Candidates,
        UsageMetadata? UsageMetadata,
        string? ModelVersion);

    private sealed record Candidate(Content? Content, string? FinishReason);

    private sealed record Content(List<Part>? Parts);

    private sealed record Part(string? Text);

    private sealed record UsageMetadata(int? PromptTokenCount, int? CandidatesTokenCount, int? TotalTokenCount);
}
