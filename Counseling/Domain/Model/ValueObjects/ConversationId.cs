using VocaFy.NextPath.Platform.Shared.Domain.Model.ValueObjects;

namespace VocaFy.NextPath.Platform.Counseling.Domain.Model.ValueObjects;

public readonly record struct ConversationId(Guid Value) : IEntityId<Guid>
{
    public static ConversationId New() => new(Guid.CreateVersion7());

    public static implicit operator Guid(ConversationId id) => id.Value;
    public static implicit operator ConversationId(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}
