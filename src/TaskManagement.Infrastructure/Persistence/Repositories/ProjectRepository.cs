using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces.Repositories;

namespace TaskManagement.Infrastructure.Persistence.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly ApplicationDbContext _context;

    public ProjectRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Project?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await _context.Projects.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<Project?> GetByIdIncludingTaskAsync(int id, CancellationToken cancellationToken = default)
        => await _context.Projects.Include(p => p.Tasks).FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Project>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _context.Projects.AsNoTracking().OrderByDescending(p => p.CreatedAt).ToListAsync(cancellationToken);

    public async Task<bool> ExistsWithNameAsync(string name, int? excludeId = null, CancellationToken cancellationToken = default)
        => await _context.Projects.AnyAsync(
            p => p.Name == name && (excludeId == null || p.Id != excludeId),
            cancellationToken);

    public async Task<Project> AddAsync(Project project, CancellationToken cancellationToken = default)
    {
        await _context.Projects.AddAsync(project, cancellationToken);
        return project;
    }

    public void Update(Project project)
        => _context.Projects.Update(project);

    public void Delete(Project project)
        => _context.Projects.Remove(project);
}
