using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.OutboundServices;
using VocaFy.NextPath.Platform.Assessments.Infrastructure.AI.Gemini;
using static VocaFy.NextPath.Platform.Tests.Assessments.TestData;

namespace VocaFy.NextPath.Platform.Tests.Assessments;

public class GeminiQuestionGeneratorTests
{
    private const string ApiKey = "test-secret-key";

    private static readonly QuestionGenerationRequest Request = new(Blueprint, "Test de Holland",
        [new ReferenceQuestion("¿Qué prefieres?", ["Pintar", "Ayudar"])], []);

    /// <summary>Each test uses its own model id because verified models are cached process-wide.</summary>
    private static (GeminiQuestionGenerator Generator, StubHandler Handler) Create(params Func<HttpRequestMessage, HttpResponseMessage>[] steps)
    {
        var handler = new StubHandler(steps);
        var options = new GeminiOptions
        {
            ApiKey = ApiKey, Model = $"model-{Guid.NewGuid():N}", RetryBaseDelayMilliseconds = 0,
            MaxRetryDelayMilliseconds = 0, MaxTransportRetries = 2, TimeoutSeconds = 1
        };
        var client = new HttpClient(handler) { BaseAddress = new Uri(options.BaseUrl) };
        return (new GeminiQuestionGenerator(client, Options.Create(options), NullLogger<GeminiQuestionGenerator>.Instance),
            handler);
    }

    private static HttpResponseMessage ModelOk(HttpRequestMessage _) => new(HttpStatusCode.OK)
    {
        Content = new StringContent("{\"name\":\"models/x\"}", Encoding.UTF8, "application/json")
    };

    private static HttpResponseMessage Status(HttpStatusCode status) => new(status);

    private static HttpResponseMessage GenerateOk(HttpRequestMessage _) => new(HttpStatusCode.OK)
    {
        Content = new StringContent(JsonSerializer.Serialize(new
        {
            candidates = new[] { new { content = new { parts = new[] { new { text = ValidJson() } } }, finishReason = "STOP" } },
            usageMetadata = new { promptTokenCount = 900, candidatesTokenCount = 2100 }
        }), Encoding.UTF8, "application/json")
    };

    [Fact]
    public async Task Verifies_the_model_then_requests_structured_json_with_the_key_in_a_header()
    {
        var (generator, handler) = Create(ModelOk, GenerateOk);

        var response = await generator.GenerateAsync(Request, default);

        Assert.Equal(ValidJson(), response.Json);
        Assert.Equal(GeminiPromptBuilder.PromptVersion, response.PromptVersion);
        Assert.Equal(HttpMethod.Get, handler.Requests[0].Method);
        Assert.EndsWith(":generateContent", handler.Requests[1].Uri);
        Assert.All(handler.Requests, r =>
        {
            Assert.Equal(ApiKey, r.ApiKey);
            Assert.DoesNotContain(ApiKey, r.Uri);
        });
        using var body = JsonDocument.Parse(handler.Requests[1].Body!);
        var config = body.RootElement.GetProperty("generationConfig");
        Assert.Equal("application/json", config.GetProperty("responseMimeType").GetString());
        Assert.Equal("array", config.GetProperty("responseSchema").GetProperty("properties")
            .GetProperty("questions").GetProperty("type").GetString());
    }

    [Fact]
    public async Task Retries_429_and_503_with_backoff_and_then_succeeds()
    {
        var (generator, handler) = Create(ModelOk, _ => Status(HttpStatusCode.TooManyRequests),
            _ => Status(HttpStatusCode.ServiceUnavailable), GenerateOk);

        var response = await generator.GenerateAsync(Request, default);

        Assert.Equal(ValidJson(), response.Json);
        Assert.Equal(4, handler.Requests.Count);
    }

    [Fact]
    public async Task Persistent_503_ends_as_unavailable_after_limited_retries()
    {
        var (generator, handler) = Create(ModelOk, _ => Status(HttpStatusCode.ServiceUnavailable),
            _ => Status(HttpStatusCode.ServiceUnavailable), _ => Status(HttpStatusCode.ServiceUnavailable),
            _ => throw new InvalidOperationException("no more retries expected"));

        var error = await Assert.ThrowsAsync<QuestionGeneratorUnavailableException>(() =>
            generator.GenerateAsync(Request, default));

        Assert.Equal("gemini-http-503", error.Message);
        Assert.Equal(4, handler.Requests.Count);
    }

    [Fact]
    public async Task Unknown_model_is_reported_without_retrying()
    {
        var (generator, handler) = Create(_ => Status(HttpStatusCode.NotFound));

        var error = await Assert.ThrowsAsync<QuestionGeneratorUnavailableException>(() =>
            generator.GenerateAsync(Request, default));

        Assert.Equal("gemini-model-not-found", error.Message);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task Connection_errors_and_timeouts_end_as_unavailable()
    {
        var (connection, _) = Create(_ => throw new HttpRequestException("refused"),
            _ => throw new HttpRequestException("refused"), _ => throw new HttpRequestException("refused"));
        var (timeout, _) = Create(_ => throw new TaskCanceledException(), _ => throw new TaskCanceledException(),
            _ => throw new TaskCanceledException());

        var connectionError = await Assert.ThrowsAsync<QuestionGeneratorUnavailableException>(() =>
            connection.GenerateAsync(Request, default));
        var timeoutError = await Assert.ThrowsAsync<QuestionGeneratorUnavailableException>(() =>
            timeout.GenerateAsync(Request, default));

        Assert.StartsWith("gemini-connection-error", connectionError.Message);
        Assert.Equal("gemini-timeout", timeoutError.Message);
    }

    [Fact]
    public async Task Caller_cancellation_is_not_swallowed()
    {
        var (generator, _) = Create(ModelOk, GenerateOk);
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => generator.GenerateAsync(Request, cancelled.Token));
    }

    [Fact]
    public async Task Missing_api_key_never_calls_the_network()
    {
        var handler = new StubHandler([]);
        var generator = new GeminiQuestionGenerator(new HttpClient(handler) { BaseAddress = new Uri("https://x/") },
            Options.Create(new GeminiOptions { ApiKey = "" }), NullLogger<GeminiQuestionGenerator>.Instance);

        var error = await Assert.ThrowsAsync<QuestionGeneratorUnavailableException>(() =>
            generator.GenerateAsync(Request, default));

        Assert.Equal("gemini-not-configured", error.Message);
        Assert.Empty(handler.Requests);
    }

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage>[] steps) : HttpMessageHandler
    {
        private int _index;
        public List<(HttpMethod Method, string Uri, string? ApiKey, string? Body)> Requests { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
            Requests.Add((request.Method, request.RequestUri!.ToString(),
                request.Headers.TryGetValues("x-goog-api-key", out var keys) ? keys.Single() : null, body));
            return steps[_index++](request);
        }
    }
}
