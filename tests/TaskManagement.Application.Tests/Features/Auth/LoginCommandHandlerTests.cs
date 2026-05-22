using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using TaskManagement.Application.Common.Exceptions;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Application.Features.Auth.Commands.Login;

namespace TaskManagement.Application.Tests.Features.Auth;

public class LoginCommandHandlerTests
{
    private readonly Mock<UserManager<IdentityUser<int>>> _userManagerMock;
    private readonly Mock<IJwtTokenService> _jwtTokenServiceMock;
    private readonly LoginCommandHandler _handler;

    public LoginCommandHandlerTests()
    {
        var store = new Mock<IUserStore<IdentityUser<int>>>();
        _userManagerMock = new Mock<UserManager<IdentityUser<int>>>(
            store.Object, null!, null!, null!, null!, null!, null!, null!, null!);

        _jwtTokenServiceMock = new Mock<IJwtTokenService>();

        _handler = new LoginCommandHandler(_userManagerMock.Object, _jwtTokenServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCredentials_ReturnsLoginResult()
    {
        var user = new IdentityUser<int> { Id = 1, Email = "test@test.com", UserName = "test@test.com" };
        var command = new LoginCommand("test@test.com", "Password123");

        _userManagerMock.Setup(m => m.FindByEmailAsync("test@test.com")).ReturnsAsync(user);
        _userManagerMock.Setup(m => m.CheckPasswordAsync(user, "Password123")).ReturnsAsync(true);
        _userManagerMock.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string> { "User" });
        _jwtTokenServiceMock.Setup(j => j.GenerateToken(1, "test@test.com", "User")).Returns("jwt-token");

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Token.Should().Be("jwt-token");
        result.Email.Should().Be("test@test.com");
        result.Role.Should().Be("User");
    }

    [Fact]
    public async Task Handle_UserNotFound_ThrowsNotFoundException()
    {
        var command = new LoginCommand("notfound@test.com", "Password123");

        _userManagerMock.Setup(m => m.FindByEmailAsync("notfound@test.com")).ReturnsAsync((IdentityUser<int>?)null);

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_InvalidPassword_ThrowsUnauthorizedAccessException()
    {
        var user = new IdentityUser<int> { Id = 1, Email = "test@test.com", UserName = "test@test.com" };
        var command = new LoginCommand("test@test.com", "WrongPassword");

        _userManagerMock.Setup(m => m.FindByEmailAsync("test@test.com")).ReturnsAsync(user);
        _userManagerMock.Setup(m => m.CheckPasswordAsync(user, "WrongPassword")).ReturnsAsync(false);

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }
}
