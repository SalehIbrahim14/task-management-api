using MediatR;
using TaskManagement.Application.Features.Projects.DTOs;

namespace TaskManagement.Application.Features.Projects.Queries.GetAllProjects;

public record GetAllProjectsQuery : IRequest<IReadOnlyList<ProjectDto>>;
