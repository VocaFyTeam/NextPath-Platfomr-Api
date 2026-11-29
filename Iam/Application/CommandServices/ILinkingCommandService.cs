using VocaFy.NextPath.Platform.Iam.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ReadModels;
using VocaFy.NextPath.Platform.Shared.Application.Model;

namespace VocaFy.NextPath.Platform.Iam.Application.CommandServices;

public interface ILinkingCommandService
{
    Task<Result<StudentRequestView>> Handle(
        SendStudentRequestCommand command,
        CancellationToken cancellationToken);

    Task<Result<(StudentRequestView request, AssignmentView assignment)>> Handle(
        AcceptStudentRequestCommand command,
        CancellationToken cancellationToken);

    Task<Result<StudentRequestView>> Handle(
        RejectStudentRequestCommand command,
        CancellationToken cancellationToken);

    Task<Result<StudentRequestView>> Handle(
        CancelStudentRequestCommand command,
        CancellationToken cancellationToken);

    Task<Result<AssignmentView>> Handle(
        EndAssignmentCommand command,
        CancellationToken cancellationToken);
}