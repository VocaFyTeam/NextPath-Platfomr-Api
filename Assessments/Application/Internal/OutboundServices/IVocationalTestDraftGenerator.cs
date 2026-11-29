using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Assessments.Application.Internal.OutboundServices;

public interface IVocationalTestDraftGenerator
{
    Task<GeneratedTestDraft> GenerateAsync(TestDraftBrief brief, CancellationToken cancellationToken);
}

public record GeneratedTestDraft(string AssistantMessage, TestDraftContent Content);
