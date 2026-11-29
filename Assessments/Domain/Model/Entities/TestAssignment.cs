namespace VocaFy.NextPath.Platform.Assessments.Domain.Model.Entities;

public class TestAssignment
{
    protected TestAssignment()
    {
    }

    public TestAssignment(Guid studentId)
    {
        StudentId = studentId;
        AssignedAt = DateTime.UtcNow;
    }

    public Guid StudentId { get; private set; }
    public DateTime AssignedAt { get; private set; }
}
