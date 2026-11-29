using Microsoft.EntityFrameworkCore;
using VocaFy.NextPath.Platform.Iam.Application.CommandServices;
using VocaFy.NextPath.Platform.Iam.Domain.Model;
using VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Iam.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Iam.Domain.Model.Errors;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ReadModels;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;
using VocaFy.NextPath.Platform.Iam.Domain.Repositories;
using VocaFy.NextPath.Platform.Shared.Application.Model;
using VocaFy.NextPath.Platform.Shared.Domain.Model.Errors;
using VocaFy.NextPath.Platform.Shared.Domain.Repositories;

namespace VocaFy.NextPath.Platform.Iam.Application.Internal.CommandServices;


public class LinkingCommandService(
    IStudentRepository studentRepository,
    IPsychologistRepository psychologistRepository,
    IStudentRequestRepository studentRequestRepository,
    IPsychologistStudentAssignmentRepository assignmentRepository,
    IUnitOfWork unitOfWork)
    : ILinkingCommandService
{
    public async Task<Result<StudentRequestView>> Handle(SendStudentRequestCommand command,
        CancellationToken cancellationToken)
    {
        var student = await studentRepository.FindByUserIdAsync(new UserId(command.RequesterUserId),
            cancellationToken);
        if (student is null) return Fail<StudentRequestView>(IamErrors.StudentProfileRequired,
            IamError.StudentProfileRequired);

        var psychologist = await psychologistRepository.FindByIdAsNoTrackingAsync(
            new PsychologistId(command.PsychologistId), cancellationToken);
        if (psychologist is null) return Fail<StudentRequestView>(IamErrors.PsychologistNotFound,
            IamError.PsychologistNotFound);

        if (await assignmentRepository.FindActiveByStudentIdAsync(student.Id, cancellationToken) is not null)
            return Fail<StudentRequestView>(IamErrors.StudentAlreadyLinked, IamError.StudentAlreadyLinked);

        if (await studentRequestRepository.FindPendingByStudentIdAsync(student.Id, cancellationToken) is not null)
            return Fail<StudentRequestView>(IamErrors.PendingRequestAlreadyExists,
                IamError.PendingRequestAlreadyExists);

        var latest = await studentRequestRepository.FindLatestAsync(student.Id, psychologist.Id, cancellationToken);
        if (latest?.Status == EStudentRequestStatus.Rejected)
            return Fail<StudentRequestView>(IamErrors.RequestPreviouslyRejected, IamError.RequestPreviouslyRejected);

        var availability = await CheckAvailabilityAsync(psychologist, cancellationToken);
        if (availability is not null) return Fail<StudentRequestView>(availability.Value.error, availability.Value.code);

        StudentRequest request;
        try
        {
            request = new StudentRequest(student.Id, psychologist.Id, command.Message);
        }
        catch (ArgumentException exception)
        {
            return Fail<StudentRequestView>(IamErrors.InvalidLinkData(exception.Message), IamError.InvalidLinkData);
        }

        await studentRequestRepository.AddAsync(request, cancellationToken);
        var saved = await TrySaveAsync(cancellationToken);
        if (saved is not null) return Fail<StudentRequestView>(saved, IamError.ConcurrentLinkChange);

        return await RequestViewAsync(request.Id, cancellationToken);
    }

    public async Task<Result<(StudentRequestView request, AssignmentView assignment)>> Handle(
        AcceptStudentRequestCommand command, CancellationToken cancellationToken)
    {
        var psychologist = await psychologistRepository.FindTrackedByUserIdAsync(new UserId(command.RequesterUserId),
            cancellationToken);
        if (psychologist is null)
            return Fail<(StudentRequestView, AssignmentView)>(IamErrors.PsychologistProfileRequired,
                IamError.PsychologistProfileRequired);

        var request = await studentRequestRepository.FindByIdAsync(new StudentRequestId(command.RequestId),
            cancellationToken);
        if (request is null)
            return Fail<(StudentRequestView, AssignmentView)>(IamErrors.StudentRequestNotFound,
                IamError.StudentRequestNotFound);
        if (!request.IsAddressedTo(psychologist.Id))
            return Fail<(StudentRequestView, AssignmentView)>(IamErrors.NotRequestParticipant,
                IamError.NotRequestParticipant);
        if (!request.IsPending)
            return Fail<(StudentRequestView, AssignmentView)>(IamErrors.RequestNotPending, IamError.RequestNotPending);

        if (await assignmentRepository.FindActiveByStudentIdAsync(request.StudentId, cancellationToken) is not null)
            return Fail<(StudentRequestView, AssignmentView)>(IamErrors.StudentAlreadyLinked,
                IamError.StudentAlreadyLinked);
        var activeStudents = await assignmentRepository.CountActiveByPsychologistIdAsync(psychologist.Id,
            cancellationToken);
        if (!psychologist.HasFreeSlots(activeStudents))
            return Fail<(StudentRequestView, AssignmentView)>(IamErrors.PsychologistAtCapacity,
                IamError.PsychologistAtCapacity);

        var student = await studentRepository.FindByIdAsync(request.StudentId, cancellationToken);
        if (student is null)
            return Fail<(StudentRequestView, AssignmentView)>(IamErrors.StudentNotFound, IamError.StudentNotFound);

        request.Accept();
        var assignment = new PsychologistStudentAssignment(request.StudentId, psychologist.Id, request.Id.Value);
        await assignmentRepository.AddAsync(assignment, cancellationToken);
        student.LinkToPsychologist(psychologist.UniqueLinkingCode);
        psychologist.RegisterLinkChange();

        var saved = await TrySaveAsync(cancellationToken);
        if (saved is not null)
            return Fail<(StudentRequestView, AssignmentView)>(saved, IamError.ConcurrentLinkChange);

        var requestView = await studentRequestRepository.FindViewByIdAsync(request.Id, cancellationToken);
        var assignmentView = await assignmentRepository.FindViewByIdAsync(assignment.Id, cancellationToken);
        return Result<(StudentRequestView, AssignmentView)>.Success((requestView!, assignmentView!));
    }

    public async Task<Result<StudentRequestView>> Handle(RejectStudentRequestCommand command,
        CancellationToken cancellationToken)
    {
        var psychologist = await psychologistRepository.FindByUserIdAsync(new UserId(command.RequesterUserId),
            cancellationToken);
        if (psychologist is null)
            return Fail<StudentRequestView>(IamErrors.PsychologistProfileRequired,
                IamError.PsychologistProfileRequired);

        var request = await studentRequestRepository.FindByIdAsync(new StudentRequestId(command.RequestId),
            cancellationToken);
        if (request is null)
            return Fail<StudentRequestView>(IamErrors.StudentRequestNotFound, IamError.StudentRequestNotFound);
        if (!request.IsAddressedTo(psychologist.Id))
            return Fail<StudentRequestView>(IamErrors.NotRequestParticipant, IamError.NotRequestParticipant);
        if (!request.IsPending)
            return Fail<StudentRequestView>(IamErrors.RequestNotPending, IamError.RequestNotPending);

        request.Reject();
        var saved = await TrySaveAsync(cancellationToken);
        if (saved is not null) return Fail<StudentRequestView>(saved, IamError.ConcurrentLinkChange);
        return await RequestViewAsync(request.Id, cancellationToken);
    }

    public async Task<Result<StudentRequestView>> Handle(CancelStudentRequestCommand command,
        CancellationToken cancellationToken)
    {
        var student = await studentRepository.FindByUserIdAsync(new UserId(command.RequesterUserId),
            cancellationToken);
        if (student is null)
            return Fail<StudentRequestView>(IamErrors.StudentProfileRequired, IamError.StudentProfileRequired);

        var request = await studentRequestRepository.FindByIdAsync(new StudentRequestId(command.RequestId),
            cancellationToken);
        if (request is null)
            return Fail<StudentRequestView>(IamErrors.StudentRequestNotFound, IamError.StudentRequestNotFound);
        if (!request.IsSentBy(student.Id))
            return Fail<StudentRequestView>(IamErrors.NotRequestParticipant, IamError.NotRequestParticipant);
        if (!request.IsPending)
            return Fail<StudentRequestView>(IamErrors.RequestNotPending, IamError.RequestNotPending);

        request.Cancel();
        var saved = await TrySaveAsync(cancellationToken);
        if (saved is not null) return Fail<StudentRequestView>(saved, IamError.ConcurrentLinkChange);
        return await RequestViewAsync(request.Id, cancellationToken);
    }

    public async Task<Result<AssignmentView>> Handle(EndAssignmentCommand command,
        CancellationToken cancellationToken)
    {
        var assignment = await assignmentRepository.FindByIdAsync(
            new PsychologistStudentAssignmentId(command.AssignmentId), cancellationToken);
        if (assignment is null)
            return Fail<AssignmentView>(IamErrors.AssignmentNotFound, IamError.AssignmentNotFound);

        var requesterUserId = new UserId(command.RequesterUserId);
        EUserRole endedBy;
        var requesterStudent = await studentRepository.FindByUserIdAsync(requesterUserId, cancellationToken);
        if (requesterStudent is not null && assignment.Involves(requesterStudent.Id))
        {
            endedBy = EUserRole.Student;
        }
        else
        {
            var requesterPsychologist = await psychologistRepository.FindByUserIdAsync(requesterUserId,
                cancellationToken);
            if (requesterPsychologist is null || !assignment.Involves(requesterPsychologist.Id))
                return Fail<AssignmentView>(IamErrors.NotAssignmentParticipant, IamError.NotAssignmentParticipant);
            endedBy = EUserRole.Psychologist;
        }

        if (!assignment.IsActive)
            return Fail<AssignmentView>(IamErrors.AssignmentNotActive, IamError.AssignmentNotActive);

        try
        {
            assignment.End(endedBy, command.Reason);
        }
        catch (ArgumentException exception)
        {
            return Fail<AssignmentView>(IamErrors.InvalidLinkData(exception.Message), IamError.InvalidLinkData);
        }

        var psychologist = await psychologistRepository.FindByIdAsync(assignment.PsychologistId, cancellationToken);
        psychologist?.RegisterLinkChange();
        var student = await studentRepository.FindByIdAsync(assignment.StudentId, cancellationToken);
        if (student is not null && psychologist is not null &&
            student.LinkedPsychologistCode == psychologist.UniqueLinkingCode)
            student.LinkToPsychologist(null);

        var saved = await TrySaveAsync(cancellationToken);
        if (saved is not null) return Fail<AssignmentView>(saved, IamError.ConcurrentLinkChange);

        var view = await assignmentRepository.FindViewByIdAsync(assignment.Id, cancellationToken);
        return Result<AssignmentView>.Success(view!);
    }

    private async Task<(Error error, IamError code)?> CheckAvailabilityAsync(Psychologist psychologist,
        CancellationToken cancellationToken)
    {
        if (!psychologist.IsAcceptingRequests)
            return (IamErrors.PsychologistNotAcceptingRequests, IamError.PsychologistNotAcceptingRequests);

        var activeStudents = await assignmentRepository.CountActiveByPsychologistIdAsync(psychologist.Id,
            cancellationToken);
        return psychologist.HasFreeSlots(activeStudents)
            ? null
            : (IamErrors.PsychologistAtCapacity, IamError.PsychologistAtCapacity);
    }

    private async Task<Error?> TrySaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await unitOfWork.CompleteAsync(cancellationToken);
            return null;
        }
        catch (DbUpdateException)
        {
            return IamErrors.ConcurrentLinkChange;
        }
    }

    private async Task<Result<StudentRequestView>> RequestViewAsync(StudentRequestId id,
        CancellationToken cancellationToken)
    {
        var view = await studentRequestRepository.FindViewByIdAsync(id, cancellationToken);
        return view is null
            ? Fail<StudentRequestView>(IamErrors.StudentRequestNotFound, IamError.StudentRequestNotFound)
            : Result<StudentRequestView>.Success(view);
    }

    private static Result<T> Fail<T>(Error error, IamError code) => Result<T>.Failure(error, code);
}
