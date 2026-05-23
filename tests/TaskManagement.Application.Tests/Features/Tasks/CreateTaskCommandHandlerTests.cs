using FluentAssertions;
using Moq;
using TaskManagement.Application.Common.Exceptions;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Application.Features.Tasks.Commands.CreateTask;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Domain.Interfaces.Repositories;

namespace TaskManagement.Application.Tests.Features.Tasks;

public class CreateTaskCommandHandlerTests
{
    private readonly Mock<ITaskRepository> _taskRepositoryMock;
    private readonly Mock<IProjectRepository> _projectRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<ICacheService> _cacheServiceMock;
    private readonly CreateTaskCommandHandler _handler;

    public CreateTaskCommandHandlerTests()
    {
        _taskRepositoryMock = new Mock<ITaskRepository>();
        _projectRepositoryMock = new Mock<IProjectRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _cacheServiceMock = new Mock<ICacheService>();

        _handler = new CreateTaskCommandHandler(
            _taskRepositoryMock.Object,
            _projectRepositoryMock.Object,
            _unitOfWorkMock.Object,
            _cacheServiceMock.Object);
    }

    private static Project CreateProjectWithId(int id)
    {
        var project = new Project("Test Project", null, 1);
        typeof(Project).GetProperty("Id")!.SetValue(project, id);
        return project;
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsTaskDto()
    {
        var project = CreateProjectWithId(1);
        var command = new CreateTaskCommand("Task 1", "Desc", null, ProjectTaskPriority.High, ProjectId: 1);

        _projectRepositoryMock
            .Setup(r => r.GetByIdIncludingTaskAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(project);
        _taskRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<ProjectTask>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProjectTask t, CancellationToken _) => t);
        _unitOfWorkMock
            .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Title.Should().Be("Task 1");
        result.Priority.Should().Be(ProjectTaskPriority.High);
        result.Status.Should().Be(ProjectTaskStatus.Todo);
        result.ProjectId.Should().Be(1);
    }

    [Fact]
    public async Task Handle_ProjectNotFound_ThrowsNotFoundException()
    {
        var command = new CreateTaskCommand("Task 1", null, null, ProjectTaskPriority.Low, ProjectId: 99);

        _projectRepositoryMock
            .Setup(r => r.GetByIdIncludingTaskAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Project?)null);

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_ValidCommand_InvalidatesTaskCache()
    {
        var project = CreateProjectWithId(1);
        var command = new CreateTaskCommand("Cache Test Task", null, null, ProjectTaskPriority.Low, ProjectId: 1);

        _projectRepositoryMock
            .Setup(r => r.GetByIdIncludingTaskAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(project);
        _taskRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<ProjectTask>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProjectTask t, CancellationToken _) => t);

        await _handler.Handle(command, CancellationToken.None);

        _cacheServiceMock.Verify(c => c.RemoveAsync("tasks:project:1", It.IsAny<CancellationToken>()), Times.Once);
    }
}
