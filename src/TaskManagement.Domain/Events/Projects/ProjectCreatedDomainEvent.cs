using TaskManagement.Domain.Common;

namespace TaskManagement.Domain.Events.Projects;

public sealed class ProjectCreatedDomainEvent(int projectId, string name, int ownerId) : DomainEvent
{
    public int ProjectId { get; } = projectId;
    public string Name { get; } = name;
    public int OwnerId { get; } = ownerId;
}
