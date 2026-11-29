using VocaFy.NextPath.Platform.Shared.Domain.Model.ValueObjects;
namespace VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects;

public readonly record struct AssessmentVersionId(Guid Value) : IEntityId<Guid>
{
    public static AssessmentVersionId New() => new(Guid.CreateVersion7());
    public static implicit operator Guid(AssessmentVersionId id) => id.Value;
    public static implicit operator AssessmentVersionId(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}
