using TaskManagement.Domain.Common;

namespace TaskManagement.Domain.Events.Projects;

public sealed class ProjectUpdatedDomainEvent(int projectId, string newName) : DomainEvent
{
    public int ProjectId { get; } = projectId;
    public string NewName { get; } = newName;
}
