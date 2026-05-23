using TaskManagement.Domain.Common;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Events.Projects;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Domain.Entities;

public class Project : AggregateRoot
{
    private Project() { }

    public Project(string name, string? description, int ownerId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Project name cannot be empty.");

        if (name.Length > 200)
            throw new DomainException("Project name cannot exceed 200 characters.");

        if (ownerId <= 0)
            throw new DomainException("OwnerId must be a valid positive integer.");

        Name = name;
        Description = description;
        OwnerId = ownerId;
        CreatedAt = DateTime.UtcNow;

        RaiseDomainEvent(new ProjectCreatedDomainEvent(Id, Name, OwnerId));
    }

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public int OwnerId { get; private set; }

    private readonly List<ProjectTask> _tasks = [];
    public IReadOnlyCollection<ProjectTask> Tasks => _tasks.AsReadOnly();

    public void Update(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Project name cannot be empty.");

        if (name.Length > 200)
            throw new DomainException("Project name cannot exceed 200 characters.");

        Name = name;
        Description = description;

        RaiseDomainEvent(new ProjectUpdatedDomainEvent(Id, Name));
    }

    public ProjectTask AddTask(string title, string? description, DateTime? dueDate, ProjectTaskPriority priority)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Task title cannot be empty.");

        if (_tasks.Any(t => t.Title.Equals(title, StringComparison.OrdinalIgnoreCase)))
            throw new DomainException($"A task with the title '{title}' already exists in this project.");

        var task = new ProjectTask(title, description, dueDate, priority, Id);
        _tasks.Add(task);

        return task;
    }
}
