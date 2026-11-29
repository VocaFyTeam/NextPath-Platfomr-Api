using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.OutboundServices;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.QuestionGeneration;
using VocaFy.NextPath.Platform.Assessments.Infrastructure.AI.Gemini;
using static VocaFy.NextPath.Platform.Tests.Assessments.TestData;

namespace VocaFy.NextPath.Platform.Tests.Assessments;

/// <summary>Runs only when the GEMINI_API_KEY environment variable is set (controlled environment).</summary>
public sealed class GeminiLiveFactAttribute : FactAttribute
{
    public GeminiLiveFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("GEMINI_API_KEY")))
            Skip = "Set GEMINI_API_KEY to run the live Gemini integration test.";
    }
}

public class GeminiLiveIntegrationTests
{
    [GeminiLiveFact]
    public async Task Real_Gemini_call_returns_a_question_set_that_passes_validation()
    {
        var options = new GeminiOptions { ApiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY")! };
        var client = new HttpClient { BaseAddress = new Uri(options.BaseUrl) };
        var generator = new GeminiQuestionGenerator(client, Options.Create(options),
            NullLogger<GeminiQuestionGenerator>.Instance);
        var request = new QuestionGenerationRequest(Blueprint, "Test de Holland", [], []);

        var response = await generator.GenerateAsync(request, default);
        var validation = GeneratedQuestionSetValidator.Validate(response.Json, Blueprint);
        if (!validation.IsValid)
        {
            // Same policy as production: one corrective retry with the detected errors.
            response = await generator.GenerateAsync(request with { PreviousErrors = validation.Errors }, default);
            validation = GeneratedQuestionSetValidator.Validate(response.Json, Blueprint);
        }

        Assert.True(validation.IsValid, string.Join("\n", validation.Errors));
        Assert.Equal(Blueprint.TotalQuestions, validation.Questions.Count);
        File.WriteAllText(Path.Combine(Path.GetTempPath(), "nextpath-gemini-sample.json"), response.Json);
    }
}
