using TaskManagement.Domain.Common;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Events.Tasks;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Domain.Entities;

public class ProjectTask : AggregateRoot
{
    private ProjectTask() { }

    internal ProjectTask(string title, string? description, DateTime? dueDate, ProjectTaskPriority priority, int projectId)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Task title cannot be empty.");

        if (title.Length > 200)
            throw new DomainException("Task title cannot exceed 200 characters.");

        if (projectId <= 0)
            throw new DomainException("ProjectId must be a valid positive integer.");

        if (dueDate.HasValue && dueDate.Value < DateTime.UtcNow.Date)
            throw new DomainException("Due date cannot be in the past.");

        Title = title;
        Description = description;
        DueDate = dueDate;
        Priority = priority;
        ProjectId = projectId;
        Status = ProjectTaskStatus.Todo;

        RaiseDomainEvent(new TaskCreatedDomainEvent(Id, Title, ProjectId, Priority));
    }

    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public ProjectTaskStatus Status { get; private set; }
    public DateTime? DueDate { get; private set; }
    public ProjectTaskPriority Priority { get; private set; }
    public int ProjectId { get; private set; }

    public Project Project { get; private set; } = null!;

    public void UpdateStatus(ProjectTaskStatus newStatus)
    {
        if (Status == newStatus)
            throw new DomainException($"Task is already in '{newStatus}' status.");

        if (Status == ProjectTaskStatus.Done)
            throw new DomainException("Cannot change the status of a completed task.");

        var oldStatus = Status;
        Status = newStatus;

        RaiseDomainEvent(new TaskStatusChangedDomainEvent(Id, oldStatus, newStatus));
    }

    public void Update(string title, string? description, DateTime? dueDate, ProjectTaskPriority priority)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Task title cannot be empty.");

        if (title.Length > 200)
            throw new DomainException("Task title cannot exceed 200 characters.");

        if (dueDate.HasValue && dueDate.Value < DateTime.UtcNow.Date)
            throw new DomainException("Due date cannot be in the past.");

        Title = title;
        Description = description;
        DueDate = dueDate;
        Priority = priority;
    }
}
