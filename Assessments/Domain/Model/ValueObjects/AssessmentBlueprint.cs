namespace VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;

public record BlueprintDimension(string Code, string Name, string Explores, IReadOnlyList<string> Indicators,
    int QuestionCount);


public record AssessmentBlueprint(string Code, string Version, IReadOnlyList<BlueprintDimension> Dimensions)
{

    public static readonly AssessmentBlueprint Default = new("NP-VOC", "2026.11-v1",
    [
        new BlueprintDimension("interests", "Intereses", "Actividades y campos que atraen al estudiante.",
            ["investigación", "tecnología", "salud", "arte", "gestión"], 3),
        new BlueprintDimension("strengths", "Fortalezas percibidas",
            "Actividades que el estudiante cree realizar bien.",
            ["análisis", "comunicación", "creatividad", "organización"], 3),
        new BlueprintDimension("values", "Valores profesionales", "Qué espera encontrar en su vida laboral.",
            ["impacto social", "autonomía", "estabilidad", "aprendizaje"], 2),
        new BlueprintDimension("work-preferences", "Preferencias laborales",
            "Entornos y formas de trabajo preferidos.",
            ["individual o colaborativo", "práctico o teórico", "campo u oficina"], 2)
    ]);

    public int OptionsPerQuestion => Enum.GetValues<EAffinityDimension>().Length;

    public int TotalQuestions => Dimensions.Sum(dimension => dimension.QuestionCount);

    public BlueprintDimension? FindDimension(string? code) =>
        Dimensions.FirstOrDefault(dimension => string.Equals(dimension.Code, code, StringComparison.OrdinalIgnoreCase));
}
