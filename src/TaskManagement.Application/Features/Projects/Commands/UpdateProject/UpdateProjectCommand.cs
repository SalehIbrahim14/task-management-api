using MediatR;
using TaskManagement.Application.Features.Projects.DTOs;

namespace TaskManagement.Application.Features.Projects.Commands.UpdateProject;

public record UpdateProjectCommand(int Id, string Name, string? Description) : IRequest<ProjectDto>;
