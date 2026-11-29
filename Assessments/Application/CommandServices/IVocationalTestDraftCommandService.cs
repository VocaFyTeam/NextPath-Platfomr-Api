using VocaFy.NextPath.Platform.Assessments.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Assessments.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Shared.Application.Model;

namespace VocaFy.NextPath.Platform.Assessments.Application.CommandServices;

public record TestDraftGeneration(VocationalTest Test, string AssistantMessage);

public interface IVocationalTestDraftCommandService
{
    Task<Result<TestDraftGeneration>> Handle(GenerateTestDraftCommand command, CancellationToken cancellationToken);

    Task<Result<VocationalTest>> Handle(UpdateTestDraftCommand command, CancellationToken cancellationToken);

    Task<Result<VocationalTest>> Handle(PublishVocationalTestCommand command, CancellationToken cancellationToken);

    Task<Result> Handle(DeleteTestDraftCommand command, CancellationToken cancellationToken);
}
