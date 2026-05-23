using TaskManagement.Domain.Common;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Domain.Events.Tasks;

public sealed class TaskStatusChangedDomainEvent(int taskId, ProjectTaskStatus oldStatus, ProjectTaskStatus newStatus) : DomainEvent
{
    public int TaskId { get; } = taskId;
    public ProjectTaskStatus OldStatus { get; } = oldStatus;
    public ProjectTaskStatus NewStatus { get; } = newStatus;
}
