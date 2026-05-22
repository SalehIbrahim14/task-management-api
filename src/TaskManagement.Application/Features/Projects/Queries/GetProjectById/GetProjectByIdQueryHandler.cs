using MediatR;
using TaskManagement.Application.Common.Exceptions;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Application.Features.Projects.DTOs;
using TaskManagement.Domain.Interfaces.Repositories;

namespace TaskManagement.Application.Features.Projects.Queries.GetProjectById;

public class GetProjectByIdQueryHandler : IRequestHandler<GetProjectByIdQuery, ProjectDto>
{
    private readonly IProjectRepository _projectRepository;
    private readonly ICacheService _cacheService;

    public GetProjectByIdQueryHandler(IProjectRepository projectRepository, ICacheService cacheService)
    {
        _projectRepository = projectRepository;
        _cacheService = cacheService;
    }

    public async Task<ProjectDto> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"projects:{request.Id}";
        var cached = await _cacheService.GetAsync<ProjectDto>(cacheKey, cancellationToken);
        if (cached != null)
            return cached;

        var project = await _projectRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Project), request.Id);

        var dto = new ProjectDto(project.Id, project.Name, project.Description, project.CreatedAt, project.OwnerId);
        await _cacheService.SetAsync(cacheKey, dto, TimeSpan.FromMinutes(5), cancellationToken);

        return dto;
    }
}
