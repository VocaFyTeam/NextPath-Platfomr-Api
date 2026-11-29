using System.Globalization;
using System.Text;
using System.Text.Json;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Assessments.Application.Internal.QuestionGeneration;

public record QuestionSetValidationResult(IReadOnlyList<string> Errors, IReadOnlyList<GeneratedQuestionData> Questions)
{
    public bool IsValid => Errors.Count == 0;
}

public static class GeneratedQuestionSetValidator
{
    public const int MinTextLength = 15;
    public const int MaxTextLength = 300;
    public const int MinOptionLength = 3;
    public const int MaxOptionLength = 160;
    public const int MaxIndicatorLength = 80;
    public const double MaxSimilarity = 0.6;

    private static readonly string[] LeadingPhrases =
    [
        "no crees", "no te parece", "deberias", "la mejor opcion", "respuesta correcta", "obviamente",
        "claramente", "sin duda", "es mejor"
    ];

    private static readonly HashSet<string> Professions =
    [
        "medico", "medica", "ingeniero", "ingeniera", "abogado", "abogada", "psicologo", "psicologa", "contador",
        "contadora", "arquitecto", "arquitecta", "enfermero", "enfermera", "programador", "programadora",
        "disenador", "disenadora", "profesor", "profesora", "docente", "veterinario", "veterinaria", "odontologo",
        "odontologa", "economista", "periodista", "chef", "piloto", "policia", "militar", "actor", "actriz",
        "cientifico", "cientifica", "empresario", "empresaria", "gerente"
    ];

    private static readonly HashSet<string> StopWords =
    [
        "que", "con", "para", "por", "una", "uno", "los", "las", "del", "como", "mas", "cual", "cuando", "donde",
        "este", "esta", "esto", "estas", "estos", "tus", "sus", "te", "tu", "mi", "me", "en", "el", "la", "de",
        "y", "o", "a", "un", "al", "lo", "se", "si", "es"
    ];

    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public static QuestionSetValidationResult Validate(string json, AssessmentBlueprint blueprint)
    {
        var errors = new List<string>();
        QuestionSetPayload? payload;
        try
        {
            payload = JsonSerializer.Deserialize<QuestionSetPayload>(json, JsonOptions);
        }
        catch (JsonException exception)
        {
            return Fail($"La respuesta no es un JSON válido ({exception.Message.Split('.')[0]}).");
        }

        if (payload?.Questions is not { Count: > 0 } questions)
            return Fail("El JSON debe contener un arreglo \"questions\" con preguntas.");

        if (questions.Count != blueprint.TotalQuestions)
            errors.Add($"Se esperaban exactamente {blueprint.TotalQuestions} preguntas y se recibieron {questions.Count}.");

        foreach (var dimension in blueprint.Dimensions)
        {
            var count = questions.Count(q => string.Equals(q.Dimension, dimension.Code, StringComparison.OrdinalIgnoreCase));
            if (count != dimension.QuestionCount)
                errors.Add($"La dimensión \"{dimension.Code}\" requiere {dimension.QuestionCount} preguntas y tiene {count}.");
        }

        var result = new List<GeneratedQuestionData>();
        var tokenSets = new List<(int Number, HashSet<string> Tokens)>();
        for (var index = 0; index < questions.Count; index++)
        {
            var number = index + 1;
            var question = questions[index];
            var questionErrors = ValidateQuestion(question, number, blueprint);
            errors.AddRange(questionErrors);
            if (questionErrors.Count > 0) continue;

            var tokens = Tokenize(question.Text!);
            foreach (var (otherNumber, otherTokens) in tokenSets)
                if (Similarity(tokens, otherTokens) >= MaxSimilarity)
                    errors.Add($"La pregunta {number} es duplicada o demasiado similar a la pregunta {otherNumber}.");
            tokenSets.Add((number, tokens));

            result.Add(new GeneratedQuestionData(number,
                blueprint.FindDimension(question.Dimension)!.Code,
                question.Indicator!.Trim(),
                question.Text!.Trim(),
                question.Options!.Select((option, optionIndex) => new QuestionOptionData(
                    $"o{optionIndex + 1}", option.Text!.Trim(), ParseArea(option.ScoreTag)!.Value)).ToList()));
        }

        return errors.Count == 0
            ? new QuestionSetValidationResult([], result)
            : new QuestionSetValidationResult(errors, []);
    }

    private static List<string> ValidateQuestion(QuestionPayload question, int number, AssessmentBlueprint blueprint)
    {
        var errors = new List<string>();
        var prefix = $"Pregunta {number}:";

        if (blueprint.FindDimension(question.Dimension) is null)
            errors.Add($"{prefix} dimensión \"{question.Dimension}\" no permitida.");
        if (string.IsNullOrWhiteSpace(question.Indicator) || question.Indicator.Length > MaxIndicatorLength)
            errors.Add($"{prefix} el indicador es obligatorio (máximo {MaxIndicatorLength} caracteres).");

        var text = question.Text?.Trim() ?? string.Empty;
        if (text.Length is < MinTextLength or > MaxTextLength)
            errors.Add($"{prefix} el enunciado debe tener entre {MinTextLength} y {MaxTextLength} caracteres.");
        if (text.Count(c => c == '?') > 1)
            errors.Add($"{prefix} contiene más de una pregunta; formula una sola.");
        errors.AddRange(WordingErrors(text, prefix + " el enunciado"));

        var options = question.Options ?? [];
        var expected = blueprint.OptionsPerQuestion;
        if (options.Count != expected)
        {
            errors.Add($"{prefix} debe tener exactamente {expected} alternativas y tiene {options.Count}.");
            return errors;
        }

        var areas = new HashSet<EAffinityDimension>();
        var codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var texts = new HashSet<string>();
        for (var i = 0; i < options.Count; i++)
        {
            var option = options[i];
            var optionPrefix = $"{prefix} alternativa {i + 1}";
            var optionText = option.Text?.Trim() ?? string.Empty;
            if (optionText.Length is < MinOptionLength or > MaxOptionLength)
                errors.Add($"{optionPrefix} debe tener entre {MinOptionLength} y {MaxOptionLength} caracteres.");
            else if (!texts.Add(Normalize(optionText)))
                errors.Add($"{optionPrefix} repite el texto de otra alternativa.");
            if (string.IsNullOrWhiteSpace(option.Code) || !codes.Add(option.Code.Trim()))
                errors.Add($"{optionPrefix} necesita un código único.");
            if (ParseArea(option.ScoreTag) is not { } area)
                errors.Add($"{optionPrefix} tiene una etiqueta de puntuación inválida \"{option.ScoreTag}\".");
            else if (!areas.Add(area))
                errors.Add($"{optionPrefix} repite la etiqueta de puntuación \"{option.ScoreTag}\"; cada alternativa debe puntuar una dimensión distinta.");
            errors.AddRange(WordingErrors(optionText, optionPrefix));
        }

        return errors;
    }

    private static IEnumerable<string> WordingErrors(string text, string where)
    {
        var normalized = Normalize(text);
        if (LeadingPhrases.FirstOrDefault(normalized.Contains) is { } phrase)
            yield return $"{where} usa una redacción sesgada o dirigida (\"{phrase}\").";
        if (Words(normalized).FirstOrDefault(Professions.Contains) is { } profession)
            yield return $"{where} menciona una profesión (\"{profession}\"); describe actividades, no carreras.";
    }

    private static EAffinityDimension? ParseArea(string? value) =>
        Enum.GetValues<EAffinityDimension>()
            .Select(area => (EAffinityDimension?)area)
            .FirstOrDefault(area => string.Equals(area.ToString(), value?.Trim(), StringComparison.OrdinalIgnoreCase));

    private static double Similarity(HashSet<string> a, HashSet<string> b)
    {
        if (a.Count == 0 || b.Count == 0) return 0;
        var intersection = a.Count(b.Contains);
        return (double)intersection / (a.Count + b.Count - intersection);
    }

    private static HashSet<string> Tokenize(string text) =>
        Words(Normalize(text)).Where(word => word.Length > 2 && !StopWords.Contains(word)).ToHashSet();

    private static IEnumerable<string> Words(string normalized) =>
        normalized.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .Select(word => new string(word.Where(char.IsLetterOrDigit).ToArray()))
            .Where(word => word.Length > 0);

    /// <summary>Lower case without accents: "¿Diseñarías?" becomes "¿disenarias?".</summary>
    private static string Normalize(string text)
    {
        var decomposed = text.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        return new string(decomposed
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            .ToArray());
    }

    private static QuestionSetValidationResult Fail(string error) => new([error], []);

    private sealed record QuestionSetPayload(List<QuestionPayload>? Questions);

    private sealed record QuestionPayload(string? Dimension, string? Indicator, string? Text, List<OptionPayload>? Options);

    private sealed record OptionPayload(string? Code, string? Text, string? ScoreTag);
}
