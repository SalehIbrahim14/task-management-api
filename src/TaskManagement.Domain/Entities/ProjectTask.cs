using TaskManagement.Domain.Enums;

namespace TaskManagement.Domain.Entities;

public class ProjectTask
{
    private ProjectTask() { }

    public ProjectTask(string title, string? description, DateTime? dueDate, ProjectTaskPriority priority, int projectId)
    {
        Title = title;
        Description = description;
        DueDate = dueDate;
        Priority = priority;
        ProjectId = projectId;
        Status = ProjectTaskStatus.Todo;
    }

    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public ProjectTaskStatus Status { get; private set; }
    public DateTime? DueDate { get; private set; }
    public ProjectTaskPriority Priority { get; private set; }
    public int ProjectId { get; private set; }

    public Project Project { get; private set; } = null!;

    public void UpdateStatus(ProjectTaskStatus status)
    {
        Status = status;
    }
}
