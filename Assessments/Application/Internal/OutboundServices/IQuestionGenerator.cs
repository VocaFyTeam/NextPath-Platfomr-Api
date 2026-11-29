using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Assessments.Application.Internal.OutboundServices;

public interface IQuestionGenerator
{
    Task<QuestionGenerationResponse> GenerateAsync(QuestionGenerationRequest request,
        CancellationToken cancellationToken);
}

public record QuestionGenerationRequest(
    AssessmentBlueprint Blueprint,
    string TestTitle,
    IReadOnlyList<ReferenceQuestion> ApprovedExamples,
    IReadOnlyList<string> PreviousErrors);

public record ReferenceQuestion(string Text, IReadOnlyList<string> Options);

public record QuestionGenerationResponse(string Json, string ModelId, string PromptVersion);

public class QuestionGeneratorUnavailableException(string reason, Exception? innerException = null)
    : Exception(reason, innerException);
