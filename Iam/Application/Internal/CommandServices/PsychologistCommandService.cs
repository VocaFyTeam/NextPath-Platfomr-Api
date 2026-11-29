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
using VocaFy.NextPath.Platform.Shared.Domain.Repositories;

namespace VocaFy.NextPath.Platform.Iam.Application.Internal.CommandServices;

public class PsychologistCommandService(
    IPsychologistRepository psychologistRepository,
    IPsychologistStudentAssignmentRepository assignmentRepository,
    IStudentRequestRepository studentRequestRepository,
    IUnitOfWork unitOfWork)
    : IPsychologistCommandService
{
    public async Task<Result<Psychologist>> Handle(UpdatePsychologistCommand command,
        CancellationToken cancellationToken)
    {
        var psychologist = await psychologistRepository.FindByIdAsync(new PsychologistId(command.PsychologistId),
            cancellationToken);
        if (psychologist is null)
            return Result<Psychologist>.Failure(IamErrors.PsychologistNotFound, IamError.PsychologistNotFound);

        if (psychologist.UserId.Value != command.RequesterUserId)
            return Result<Psychologist>.Failure(IamErrors.ProfileOwnershipRequired,
                IamError.ProfileOwnershipRequired);

        try
        {
            psychologist.UpdateProfile(command.ProfessionalLicense, command.Specialty)
                .UpdatePresentation(command.Description, command.AvailabilityNote);
        }
        catch (ArgumentException exception)
        {
            return Result<Psychologist>.Failure(IamErrors.InvalidLinkData(exception.Message),
                IamError.InvalidLinkData);
        }

        try
        {
            await unitOfWork.CompleteAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result<Psychologist>.Failure(IamErrors.ConcurrentLinkChange, IamError.ConcurrentLinkChange);
        }

        return Result<Psychologist>.Success(psychologist);
    }

    public async Task<Result<PsychologistCapacityView>> Handle(UpdatePsychologistCapacityCommand command,
        CancellationToken cancellationToken)
    {
        var psychologist = await psychologistRepository.FindByIdAsync(new PsychologistId(command.PsychologistId),
            cancellationToken);
        if (psychologist is null)
            return Result<PsychologistCapacityView>.Failure(IamErrors.PsychologistNotFound,
                IamError.PsychologistNotFound);

        if (psychologist.UserId.Value != command.RequesterUserId)
            return Result<PsychologistCapacityView>.Failure(IamErrors.ProfileOwnershipRequired,
                IamError.ProfileOwnershipRequired);

        if (!Psychologist.IsValidMaxStudents(command.MaxStudents))
            return Result<PsychologistCapacityView>.Failure(IamErrors.InvalidCapacity, IamError.InvalidCapacity);

        var activeStudents = await assignmentRepository.CountActiveByPsychologistIdAsync(psychologist.Id,
            cancellationToken);
        if (command.MaxStudents < activeStudents)
            return Result<PsychologistCapacityView>.Failure(IamErrors.CapacityBelowActiveStudents,
                IamError.CapacityBelowActiveStudents);

        psychologist.ChangeCapacity(command.MaxStudents);
        if (command.IsAcceptingRequests) psychologist.ResumeRequests();
        else psychologist.PauseRequests();
        // Also bumps the concurrency token: an acceptance running at the same time re-validates against
        // the new capacity instead of the old one.
        psychologist.RegisterLinkChange();

        try
        {
            await unitOfWork.CompleteAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result<PsychologistCapacityView>.Failure(IamErrors.ConcurrentLinkChange,
                IamError.ConcurrentLinkChange);
        }

        var pendingRequests = await studentRequestRepository.CountPendingByPsychologistIdAsync(psychologist.Id,
            cancellationToken);
        return Result<PsychologistCapacityView>.Success(new PsychologistCapacityView(psychologist.Id.Value,
            psychologist.MaxStudents, activeStudents, pendingRequests, psychologist.IsAcceptingRequests));
    }
}
