using System.Text;
using VocaFy.NextPath.Platform.Assessments.Application.Internal.OutboundServices;
using V = VocaFy.NextPath.Platform.Assessments.Application.Internal.QuestionGeneration.GeneratedQuestionSetValidator;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Assessments.Infrastructure.AI.Gemini;

public static class GeminiPromptBuilder
{
    public const string PromptVersion = "np-questions-2026.11-v1";

    private static readonly string[] ScoreTags =
        Enum.GetValues<EAffinityDimension>().Select(area => area.ToString().ToLowerInvariant()).ToArray();

    public static string BuildSystemInstruction(AssessmentBlueprint blueprint) => $"""
        Eres especialista en orientación vocacional y redactas ítems para estudiantes de educación secundaria y
        preuniversitarios de Latinoamérica. Tu tarea es redactar preguntas y alternativas; NO calculas
        puntajes ni recomiendas carreras.

        Reglas obligatorias:
        1. Español neutro, tuteo, lenguaje claro para adolescentes. Una sola idea y un solo signo de
           interrogación por pregunta, entre {V.MinTextLength} y {V.MaxTextLength} caracteres.
        2. Cada pregunta explora únicamente la dimensión e indicador asignados.
        3. Cada pregunta tiene exactamente {blueprint.OptionsPerQuestion} alternativas. Cada alternativa
           representa una dimensión de afinidad distinta mediante "scoreTag" ({string.Join(", ", ScoreTags)}),
           sin repetir ninguna dentro de la misma pregunta.
        4. Las alternativas describen actividades, gustos o formas de trabajar, entre {V.MinOptionLength} y {V.MaxOptionLength} caracteres. Nunca
           menciones profesiones ni carreras (por ejemplo "médico" o "ingeniero").
        5. No hay respuestas correctas: todas las alternativas deben ser igual de valiosas y socialmente
           aceptables. Evita redacción dirigida ("¿no crees que...?", "deberías", "la mejor opción").
        6. No pidas datos personales ni toques temas sensibles (salud, religión, política, economía familiar,
           identidad).
        7. No repitas preguntas ni uses enunciados casi iguales; varía los contextos (colegio, hogar,
           comunidad, tiempo libre, proyectos).
        8. Responde solo con el JSON solicitado. Usa los códigos de alternativa "a", "b", "c", "d" y "e".
        """;

    public static string BuildUserPrompt(QuestionGenerationRequest request)
    {
        var blueprint = request.Blueprint;
        var prompt = new StringBuilder()
            .AppendLine($"Blueprint {blueprint.Code} versión {blueprint.Version}. Test: \"{request.TestTitle}\".")
            .AppendLine($"Genera exactamente {blueprint.TotalQuestions} preguntas con esta distribución:");

        foreach (var dimension in blueprint.Dimensions)
            prompt.AppendLine(
                $"- dimension \"{dimension.Code}\" ({dimension.Name}): {dimension.QuestionCount} preguntas. " +
                $"Explora: {dimension.Explores} Indicadores sugeridos: {string.Join(", ", dimension.Indicators)}.");

        if (request.ApprovedExamples.Count > 0)
        {
            prompt.AppendLine()
                .AppendLine("Ejemplos aprobados (solo guía de estilo y nivel; no los copies):");
            foreach (var example in request.ApprovedExamples)
                prompt.AppendLine($"- \"{example.Text}\" Alternativas: {string.Join(" | ", example.Options)}");
        }

        if (request.PreviousErrors.Count > 0)
        {
            prompt.AppendLine()
                .AppendLine("Tu respuesta anterior fue rechazada por la validación. Genera el conjunto completo " +
                            "otra vez corrigiendo estos problemas:");
            foreach (var error in request.PreviousErrors) prompt.AppendLine($"- {error}");
        }

        return prompt.ToString();
    }

 
    public static object BuildResponseSchema(AssessmentBlueprint blueprint) => new
    {
        type = "object",
        properties = new
        {
            questions = new
            {
                type = "array",
                items = new
                {
                    type = "object",
                    properties = new
                    {
                        dimension = new
                        {
                            type = "string", @enum = blueprint.Dimensions.Select(d => d.Code).ToArray()
                        },
                        indicator = new { type = "string" },
                        text = new { type = "string" },
                        options = new
                        {
                            type = "array",
                            items = new
                            {
                                type = "object",
                                properties = new
                                {
                                    code = new { type = "string" },
                                    text = new { type = "string" },
                                    scoreTag = new { type = "string", @enum = ScoreTags }
                                },
                                required = new[] { "code", "text", "scoreTag" },
                                propertyOrdering = new[] { "code", "text", "scoreTag" }
                            }
                        }
                    },
                    required = new[] { "dimension", "indicator", "text", "options" },
                    propertyOrdering = new[] { "dimension", "indicator", "text", "options" }
                }
            }
        },
        required = new[] { "questions" }
    };
}
