using VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Iam.Domain.Model.Commands;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ReadModels;
using VocaFy.NextPath.Platform.Shared.Application.Model;

namespace VocaFy.NextPath.Platform.Iam.Application.CommandServices;

public interface IPsychologistCommandService
{
    Task<Result<Psychologist>> Handle(UpdatePsychologistCommand command, CancellationToken cancellationToken);

    /// <summary>Changes the maximum number of active students and pauses / resumes new requests.</summary>
    Task<Result<PsychologistCapacityView>> Handle(UpdatePsychologistCapacityCommand command,
        CancellationToken cancellationToken);
}
