using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Features.Tasks.DTOs;

public record TaskDto(
    int Id,
    string Title,
    string? Description,
    ProjectTaskStatus Status,
    DateTime? DueDate,
    ProjectTaskPriority Priority,
    int ProjectId);
