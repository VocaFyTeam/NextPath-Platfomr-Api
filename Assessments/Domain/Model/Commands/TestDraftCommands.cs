using VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Assessments.Domain.Model.Commands;

public record GenerateTestDraftCommand(Guid UserId, Guid? DraftId, TestDraftBrief Brief);

public record UpdateTestDraftCommand(Guid UserId, Guid TestId, TestDraftContent Content);

public record PublishVocationalTestCommand(Guid UserId, Guid TestId, IReadOnlyList<Guid> StudentIds);

public record DeleteTestDraftCommand(Guid UserId, Guid TestId);
