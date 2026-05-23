using FluentAssertions;
using Moq;
using TaskManagement.Application.Common.Exceptions;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Application.Features.Projects.Commands.CreateProject;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Domain.Interfaces.Repositories;

namespace TaskManagement.Application.Tests.Features.Projects;

public class CreateProjectCommandHandlerTests
{
    private readonly Mock<IProjectRepository> _projectRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<ICacheService> _cacheServiceMock;
    private readonly CreateProjectCommandHandler _handler;

    public CreateProjectCommandHandlerTests()
    {
        _projectRepositoryMock = new Mock<IProjectRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _cacheServiceMock = new Mock<ICacheService>();

        _handler = new CreateProjectCommandHandler(
            _projectRepositoryMock.Object,
            _unitOfWorkMock.Object,
            _cacheServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsProjectDto()
    {
        var command = new CreateProjectCommand("Test Project", "Description", OwnerId: 1);

        _projectRepositoryMock
            .Setup(r => r.ExistsWithNameAsync(command.Name, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _projectRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Project p, CancellationToken _) => p);
        _unitOfWorkMock
            .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Name.Should().Be("Test Project");
        result.Description.Should().Be("Description");
        result.OwnerId.Should().Be(1);
    }

    [Fact]
    public async Task Handle_DuplicateName_ThrowsConflictException()
    {
        var command = new CreateProjectCommand("Existing Project", null, OwnerId: 1);

        _projectRepositoryMock
            .Setup(r => r.ExistsWithNameAsync(command.Name, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task Handle_ValidCommand_CallsSaveChanges()
    {
        var command = new CreateProjectCommand("Test Project", null, OwnerId: 1);

        _projectRepositoryMock
            .Setup(r => r.ExistsWithNameAsync(command.Name, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _projectRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Project p, CancellationToken _) => p);

        await _handler.Handle(command, CancellationToken.None);

        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ValidCommand_InvalidatesCacheAfterCreate()
    {
        var command = new CreateProjectCommand("Test Project", null, OwnerId: 1);

        _projectRepositoryMock
            .Setup(r => r.ExistsWithNameAsync(command.Name, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _projectRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Project p, CancellationToken _) => p);

        await _handler.Handle(command, CancellationToken.None);

        _cacheServiceMock.Verify(c => c.RemoveAsync("projects:all", It.IsAny<CancellationToken>()), Times.Once);
    }
}
