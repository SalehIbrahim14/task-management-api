using MediatR;

namespace TaskManagement.Application.Features.Auth.Commands.Register;

public record RegisterCommand(string Email, string Password, string FullName) : IRequest<RegisterResult>;

public record RegisterResult(int UserId, string Email, string FullName);
