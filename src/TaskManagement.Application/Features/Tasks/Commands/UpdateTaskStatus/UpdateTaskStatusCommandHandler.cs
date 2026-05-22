using MediatR;
using TaskManagement.Application.Common.Exceptions;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Application.Features.Tasks.DTOs;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Domain.Interfaces.Repositories;

namespace TaskManagement.Application.Features.Tasks.Commands.UpdateTaskStatus;

public class UpdateTaskStatusCommandHandler : IRequestHandler<UpdateTaskStatusCommand, TaskDto>
{
    private readonly ITaskRepository _taskRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public UpdateTaskStatusCommandHandler(
        ITaskRepository taskRepository,
        IUnitOfWork unitOfWork,
        ICacheService cacheService)
    {
        _taskRepository = taskRepository;
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<TaskDto> Handle(UpdateTaskStatusCommand request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.ProjectTask), request.Id);

        task.UpdateStatus(request.Status);
        _taskRepository.Update(task);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _cacheService.RemoveAsync($"tasks:project:{task.ProjectId}", cancellationToken);

        return new TaskDto(task.Id, task.Title, task.Description, task.Status, task.DueDate, task.Priority, task.ProjectId);
    }
}
