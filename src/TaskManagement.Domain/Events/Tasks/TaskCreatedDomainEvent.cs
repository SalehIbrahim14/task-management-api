using TaskManagement.Domain.Common;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Domain.Events.Tasks;

public sealed class TaskCreatedDomainEvent(int taskId, string title, int projectId, ProjectTaskPriority priority) : DomainEvent
{
    public int TaskId { get; } = taskId;
    public string Title { get; } = title;
    public int ProjectId { get; } = projectId;
    public ProjectTaskPriority Priority { get; } = priority;
}
