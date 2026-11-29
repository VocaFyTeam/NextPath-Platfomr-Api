using VocaFy.NextPath.Platform.Shared.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Counseling.Domain.Model.ValueObjects;

public readonly record struct MessageId(Guid Value) : IEntityId<Guid>
{
    public static MessageId New() => new(Guid.CreateVersion7());

    public static implicit operator Guid(MessageId id) => id.Value;
    public static implicit operator MessageId(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}
