using System.Text;
using System.Text.Json;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.OutboundServices;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Assessments.Infrastructure.AI.Gemini;

public class GeminiTestDraftGenerator(GeminiQuestionGenerator gemini) : IVocationalTestDraftGenerator
{
    private static readonly string[] Dimensions = Enum.GetNames<EAffinityDimension>()
        .Select(name => name.ToLowerInvariant()).ToArray();

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<GeneratedTestDraft> GenerateAsync(TestDraftBrief brief, CancellationToken cancellationToken)
    {
        var json = await gemini.GenerateJsonAsync(SystemInstruction, BuildUserPrompt(brief), ResponseSchema,
            cancellationToken);
        GeminiDraft? draft;
        try
        {
            draft = JsonSerializer.Deserialize<GeminiDraft>(json, JsonOptions);
        }
        catch (JsonException exception)
        {
            throw new QuestionGeneratorUnavailableException("gemini-invalid-json", exception);
        }

        if (draft?.Questions is null) throw new QuestionGeneratorUnavailableException("gemini-invalid-empty-draft");

        var content = TestDraftContent.Create(Fit(draft.Title, 100), Fit(draft.Description, 500),
            Fit(draft.Instructions, 500), Math.Clamp(draft.DurationMinutes, 1, 180),
            JsonSerializer.Serialize(draft.ResultsGuide ?? [], JsonOptions),
            draft.Questions
                .Where(question => (question.Options?.Count ?? 0) >= TestDraftContent.MinOptions)
                .Take(brief.QuestionCount)
                .Select(question => (Fit(question.Text, 500),
                    question.Options!.Take(TestDraftContent.MaxOptions).Select(option => (Fit(option.Text, 240),
                        Enum.TryParse<EAffinityDimension>(option.Area, true, out var area)
                            ? area
                            : EAffinityDimension.Social)))));
        return new GeneratedTestDraft(draft.AssistantMessage ?? string.Empty, content);
    }

    private static string? Fit(string? text, int maxLength)
    {
        var trimmed = text?.Trim();
        return trimmed is null || trimmed.Length <= maxLength ? trimmed : trimmed[..maxLength].TrimEnd();
    }

    private const string SystemInstruction =
        "Eres un psicologo especialista en orientacion vocacional que ayuda a otro psicologo a disenar tests " +
        "vocacionales para estudiantes de secundaria y primeros ciclos universitarios. Respondes siempre en espanol. " +
        "Cada pregunta es de opcion multiple y cada opcion se asocia a UNA dimension: artistic, social, " +
        "investigative, enterprising o conventional. Distribuye las " +
        "dimensiones de forma equilibrada, evita preguntas sesgadas, ambiguas, repetidas o que pidan datos " +
        "personales sensibles, y usa un lenguaje claro para adolescentes. resultsGuide describe como interpretar " +
        "un puntaje alto en cada dimension. assistantMessage resume brevemente que generaste o cambiaste y sugiere " +
        "una mejora. El psicologo revisara y aprobara el test antes de que lo vea cualquier estudiante.";

    private static string BuildUserPrompt(TestDraftBrief brief)
    {
        var prompt = new StringBuilder()
            .AppendLine($"Objetivo del test: {brief.Objective}")
            .AppendLine($"Area de interes: {(string.IsNullOrWhiteSpace(brief.InterestArea) ? "general" : brief.InterestArea)}")
            .AppendLine($"Cantidad exacta de preguntas: {brief.QuestionCount}")
            .AppendLine($"Caracteristicas: {(string.IsNullOrWhiteSpace(brief.Characteristics) ? "ninguna" : brief.Characteristics)}");

        if (brief.CurrentDraft is not null)
            prompt.AppendLine("Borrador actual que debes ajustar segun la conversacion:")
                .AppendLine(JsonSerializer.Serialize(new
                {
                    brief.CurrentDraft.Title,
                    brief.CurrentDraft.Description,
                    brief.CurrentDraft.Instructions,
                    Questions = brief.CurrentDraft.Questions.Select(question => new
                    {
                        question.Text,
                        Options = question.Options.Select(option => new { option.Text, Area = option.Area.ToString() })
                    })
                }, JsonOptions));

        if (brief.Conversation.Count > 0)
        {
            prompt.AppendLine("Conversacion con el psicologo (la ultima indicacion tiene prioridad):");
            foreach (var message in brief.Conversation)
                prompt.AppendLine($"- {(message.Role == "assistant" ? "Asistente" : "Psicologo")}: {message.Text}");
        }

        return prompt.ToString();
    }

    private static readonly object ResponseSchema = new
    {
        type = "OBJECT",
        properties = new Dictionary<string, object>
        {
            ["assistantMessage"] = new { type = "STRING" },
            ["title"] = new { type = "STRING" },
            ["description"] = new { type = "STRING" },
            ["instructions"] = new { type = "STRING" },
            ["durationMinutes"] = new { type = "INTEGER" },
            ["resultsGuide"] = new
            {
                type = "ARRAY",
                items = new
                {
                    type = "OBJECT",
                    properties = new Dictionary<string, object>
                    {
                        ["area"] = new { type = "STRING", @enum = Dimensions },
                        ["interpretation"] = new { type = "STRING" }
                    },
                    required = new[] { "area", "interpretation" }
                }
            },
            ["questions"] = new
            {
                type = "ARRAY",
                items = new
                {
                    type = "OBJECT",
                    properties = new Dictionary<string, object>
                    {
                        ["text"] = new { type = "STRING" },
                        ["options"] = new
                        {
                            type = "ARRAY",
                            items = new
                            {
                                type = "OBJECT",
                                properties = new Dictionary<string, object>
                                {
                                    ["text"] = new { type = "STRING" },
                                    ["area"] = new { type = "STRING", @enum = Dimensions }
                                },
                                required = new[] { "text", "area" }
                            }
                        }
                    },
                    required = new[] { "text", "options" }
                }
            }
        },
        required = new[]
            { "assistantMessage", "title", "description", "instructions", "durationMinutes", "resultsGuide", "questions" }
    };

    private sealed record GeminiDraft(
        string? AssistantMessage,
        string? Title,
        string? Description,
        string? Instructions,
        int DurationMinutes,
        List<GeminiResultGuide>? ResultsGuide,
        List<GeminiQuestion>? Questions);

    private sealed record GeminiResultGuide(string? Area, string? Interpretation);

    private sealed record GeminiQuestion(string? Text, List<GeminiOption>? Options);

    private sealed record GeminiOption(string? Text, string? Area);
}
