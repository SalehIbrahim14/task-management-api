using MediatR;
using TaskManagement.Application.Common.Exceptions;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Application.Features.Tasks.DTOs;
using TaskManagement.Domain.Interfaces.Repositories;

namespace TaskManagement.Application.Features.Tasks.Queries.GetTasksByProject;

public class GetTasksByProjectQueryHandler : IRequestHandler<GetTasksByProjectQuery, IReadOnlyList<TaskDto>>
{
    private readonly ITaskRepository _taskRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly ICacheService _cacheService;

    public GetTasksByProjectQueryHandler(
        ITaskRepository taskRepository,
        IProjectRepository projectRepository,
        ICacheService cacheService)
    {
        _taskRepository = taskRepository;
        _projectRepository = projectRepository;
        _cacheService = cacheService;
    }

    public async Task<IReadOnlyList<TaskDto>> Handle(GetTasksByProjectQuery request, CancellationToken cancellationToken)
    {
        var projectExists = await _projectRepository.GetByIdAsync(request.ProjectId, cancellationToken);
        if (projectExists is null)
            throw new NotFoundException(nameof(Domain.Entities.Project), request.ProjectId);

        var cacheKey = $"tasks:project:{request.ProjectId}";
        var cached = await _cacheService.GetAsync<IReadOnlyList<TaskDto>>(cacheKey, cancellationToken);
        if (cached != null)
            return cached;

        var tasks = await _taskRepository.GetByProjectIdAsync(request.ProjectId, cancellationToken);
        var dtos = tasks
            .Select(t => new TaskDto(t.Id, t.Title, t.Description, t.Status, t.DueDate, t.Priority, t.ProjectId))
            .ToList()
            .AsReadOnly();

        await _cacheService.SetAsync(cacheKey, (IReadOnlyList<TaskDto>)dtos, TimeSpan.FromMinutes(5), cancellationToken);

        return dtos;
    }
}
