using MediatR;
using Microsoft.AspNetCore.Identity;
using TaskManagement.Application.Common.Exceptions;

namespace TaskManagement.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, RegisterResult>
{
    private readonly UserManager<IdentityUser<int>> _userManager;

    public RegisterCommandHandler(UserManager<IdentityUser<int>> userManager)
    {
        _userManager = userManager;
    }

    public async Task<RegisterResult> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
            throw new ConflictException($"Email '{request.Email}' is already registered.");

        var user = new IdentityUser<int>
        {
            UserName = request.Email,
            Email = request.Email
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description);
            throw new Common.Exceptions.ValidationException(
                result.Errors.Select(e => new FluentValidation.Results.ValidationFailure("Identity", e.Description)));
        }

        await _userManager.AddToRoleAsync(user, "User");

        return new RegisterResult(user.Id, user.Email!, request.FullName);
    }
}
