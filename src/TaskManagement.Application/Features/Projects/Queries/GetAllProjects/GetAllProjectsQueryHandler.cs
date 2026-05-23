using MediatR;
using Microsoft.Extensions.Options;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Application.Common.Settings;
using TaskManagement.Application.Features.Projects.DTOs;
using TaskManagement.Domain.Interfaces.Repositories;

namespace TaskManagement.Application.Features.Projects.Queries.GetAllProjects;

public class GetAllProjectsQueryHandler : IRequestHandler<GetAllProjectsQuery, IReadOnlyList<ProjectDto>>
{
    private readonly IProjectRepository _projectRepository;
    private readonly ICacheService _cacheService;
    private readonly CacheSettings _cacheSettings;
    private const string CacheKey = "projects:all";

    public GetAllProjectsQueryHandler(
        IProjectRepository projectRepository,
        ICacheService cacheService,
        IOptions<CacheSettings> cacheSettings)
    {
        _projectRepository = projectRepository;
        _cacheService = cacheService;
        _cacheSettings = cacheSettings.Value;
    }

    public async Task<IReadOnlyList<ProjectDto>> Handle(GetAllProjectsQuery request, CancellationToken cancellationToken)
    {
        var cached = await _cacheService.GetAsync<IReadOnlyList<ProjectDto>>(CacheKey, cancellationToken);
        if (cached != null)
            return cached;

        var projects = await _projectRepository.GetAllAsync(cancellationToken);
        var dtos = projects
            .Select(p => new ProjectDto(p.Id, p.Name, p.Description, p.CreatedAt, p.OwnerId))
            .ToList()
            .AsReadOnly();

        await _cacheService.SetAsync(
            CacheKey,
            (IReadOnlyList<ProjectDto>)dtos,
            TimeSpan.FromMinutes(_cacheSettings.ProjectListExpiryMinutes),
            cancellationToken);

        return dtos;
    }
}
