using VocaFy.NextPath.Platform.Shared.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;

public readonly record struct PsychologistStudentAssignmentId(Guid Value) : IEntityId<Guid>
{
    public static PsychologistStudentAssignmentId New() => new(Guid.CreateVersion7());

    public static implicit operator Guid(PsychologistStudentAssignmentId id) => id.Value;
    public static implicit operator PsychologistStudentAssignmentId(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}
