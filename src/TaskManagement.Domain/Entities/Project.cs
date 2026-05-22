namespace TaskManagement.Domain.Entities;

public class Project
{
    private readonly List<ProjectTask> _tasks = new();

    private Project() { }

    public Project(string name, string? description, int ownerId)
    {
        Name = name;
        Description = description;
        OwnerId = ownerId;
        CreatedAt = DateTime.UtcNow;
    }

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public int OwnerId { get; private set; }

    public IReadOnlyCollection<ProjectTask> Tasks => _tasks.AsReadOnly();

    public void Update(string name, string? description)
    {
        Name = name;
        Description = description;
    }
}
