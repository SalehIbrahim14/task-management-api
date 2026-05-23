using MediatR;
using Microsoft.Extensions.Options;
using TaskManagement.Application.Common.Exceptions;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Application.Common.Settings;
using TaskManagement.Application.Features.Tasks.DTOs;
using TaskManagement.Domain.Interfaces.Repositories;

namespace TaskManagement.Application.Features.Tasks.Queries.GetTasksByProject;

public class GetTasksByProjectQueryHandler : IRequestHandler<GetTasksByProjectQuery, IReadOnlyList<TaskDto>>
{
    private readonly ITaskRepository _taskRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly ICacheService _cacheService;
    private readonly CacheSettings _cacheSettings;

    public GetTasksByProjectQueryHandler(
        ITaskRepository taskRepository,
        IProjectRepository projectRepository,
        ICacheService cacheService,
        IOptions<CacheSettings> cacheSettings)
    {
        _taskRepository = taskRepository;
        _projectRepository = projectRepository;
        _cacheService = cacheService;
        _cacheSettings = cacheSettings.Value;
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

        await _cacheService.SetAsync(
            cacheKey,
            (IReadOnlyList<TaskDto>)dtos,
            TimeSpan.FromMinutes(_cacheSettings.TaskListExpiryMinutes),
            cancellationToken);

        return dtos;
    }
}
