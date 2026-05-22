using MediatR;
using TaskManagement.Application.Features.Tasks.DTOs;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Features.Tasks.Commands.UpdateTaskStatus;

public record UpdateTaskStatusCommand(int Id, ProjectTaskStatus Status) : IRequest<TaskDto>;
