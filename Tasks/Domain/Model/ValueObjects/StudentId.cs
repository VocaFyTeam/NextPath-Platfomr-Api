using VocaFy.NextPath.Platform.Shared.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Tasks.Domain.Model.ValueObjects;

/// <summary>Reference to a student of the IAM context (id only, no navigation).</summary>
public readonly record struct StudentId(Guid Value) : IEntityId<Guid>
{
    public static implicit operator Guid(StudentId id) => id.Value;
    public static implicit operator StudentId(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}
