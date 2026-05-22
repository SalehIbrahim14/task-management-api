using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces.Repositories;

namespace TaskManagement.Infrastructure.Persistence.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly ApplicationDbContext _context;

    public TaskRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ProjectTask?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task<IReadOnlyList<ProjectTask>> GetByProjectIdAsync(int projectId, CancellationToken cancellationToken = default)
        => await _context.Tasks
            .Where(t => t.ProjectId == projectId)
            .OrderBy(t => t.Priority)
            .ToListAsync(cancellationToken);

    public async Task<ProjectTask> AddAsync(ProjectTask task, CancellationToken cancellationToken = default)
    {
        await _context.Tasks.AddAsync(task, cancellationToken);
        return task;
    }

    public void Update(ProjectTask task)
        => _context.Tasks.Update(task);

    public void Delete(ProjectTask task)
        => _context.Tasks.Remove(task);
}
