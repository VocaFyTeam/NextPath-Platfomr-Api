using VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates;
using VocaFy.NextPath.Platform.Iam.Domain.Model.ReadModels;
using VocaFy.NextPath.Platform.Iam.Interfaces.Rest.Resources;

namespace VocaFy.NextPath.Platform.Iam.Interfaces.Rest.Transform;

public static class PsychologistResourceFromEntityAssembler
{
    public static PsychologistResource ToResourceFromEntity(Psychologist psychologist)
    {
        ArgumentNullException.ThrowIfNull(psychologist);
        return new PsychologistResource(psychologist.Id.Value, psychologist.UserId.Value,
            psychologist.ProfessionalLicense, psychologist.Specialty, psychologist.UniqueLinkingCode,
            psychologist.Description, psychologist.AvailabilityNote, psychologist.MaxStudents,
            psychologist.IsAcceptingRequests);
    }

    public static PsychologistProfileResource ToResourceFromView(PsychologistProfileView view)
    {
        ArgumentNullException.ThrowIfNull(view);
        return new PsychologistProfileResource(view.PsychologistId, view.UserId, view.FirstName, view.LastName,
            view.FullName, view.ProfessionalLicense, view.Specialty, view.Description, view.AvailabilityNote,
            view.MaxStudents, view.ActiveStudents, view.AvailableSlots, view.IsAcceptingRequests, view.IsAvailable);
    }

    public static PsychologistCapacityResource ToResourceFromView(PsychologistCapacityView view)
    {
        ArgumentNullException.ThrowIfNull(view);
        return new PsychologistCapacityResource(view.PsychologistId, view.MaxStudents, view.ActiveStudents,
            view.AvailableSlots, view.PendingRequests, view.IsAcceptingRequests, view.IsAvailable);
    }
}
