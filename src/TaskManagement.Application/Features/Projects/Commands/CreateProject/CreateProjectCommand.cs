using MediatR;
using TaskManagement.Application.Features.Projects.DTOs;

namespace TaskManagement.Application.Features.Projects.Commands.CreateProject;

public record CreateProjectCommand(string Name, string? Description, int OwnerId) : IRequest<ProjectDto>;
