using VocaFy.NextPath.Platform.Shared.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Iam.Domain.Model.ValueObjects;

public readonly record struct StudentRequestId(Guid Value) : IEntityId<Guid>
{
    public static StudentRequestId New() => new(Guid.CreateVersion7());

    public static implicit operator Guid(StudentRequestId id) => id.Value;
    public static implicit operator StudentRequestId(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}
