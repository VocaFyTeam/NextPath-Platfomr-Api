using VocaFy.NextPath.Platform.Monitoring.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Monitoring.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Monitoring.Domain.Model.Entities;
using VocaFy.NextPath.Platform.Shared.Application.Model;

namespace VocaFy.NextPath.Platform.Monitoring.Application.CommandServices;

public interface IHistoricalProfileCommandService
{
    Task<Result<HistoricalProfile>> Handle(CreateHistoricalProfileCommand command, CancellationToken cancellationToken);
    
    Task<Result<HistoricalProfile>> Handle(UpdateHistoricalProfileCommand command, CancellationToken cancellationToken);
    
    Task<Result<ProfessionalObservation>> Handle(RecordProfessionalObservationCommand command,
        CancellationToken cancellationToken);
    
    Task<Result<HistoricalProfile>> Handle(RegisterStudentActivityCommand command, CancellationToken cancellationToken);
    
    Task<Result<IEnumerable<HistoricalProfile>>> Handle(EvaluateInactivityCommand command,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Opens (or moves) the profile of every student linked to the psychologist and returns only those
    ///     profiles, so students of other psychologists are never listed.
    /// </summary>
    Task<Result<IReadOnlyList<HistoricalProfile>>> Handle(SyncLinkedStudentProfilesCommand command,
        CancellationToken cancellationToken);
}
