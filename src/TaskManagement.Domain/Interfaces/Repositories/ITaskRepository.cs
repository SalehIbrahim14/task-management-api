using TaskManagement.Domain.Entities;

namespace TaskManagement.Domain.Interfaces.Repositories;

public interface ITaskRepository
{
    Task<ProjectTask?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProjectTask>> GetByProjectIdAsync(int projectId, CancellationToken cancellationToken = default);
    Task<ProjectTask> AddAsync(ProjectTask task, CancellationToken cancellationToken = default);
    void Update(ProjectTask task);
    void Delete(ProjectTask task);
}
