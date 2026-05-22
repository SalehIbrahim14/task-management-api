using MediatR;
using TaskManagement.Application.Features.Tasks.DTOs;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Features.Tasks.Commands.CreateTask;

public record CreateTaskCommand(
    string Title,
    string? Description,
    DateTime? DueDate,
    ProjectTaskPriority Priority,
    int ProjectId) : IRequest<TaskDto>;
