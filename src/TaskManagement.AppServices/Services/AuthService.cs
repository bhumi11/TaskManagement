using MediatR;
using TaskManagement.AppServices.Contracts;
using TaskManagement.Command.Auth;
using TaskManagement.DTO.Models.Auth;

namespace TaskManagement.AppServices.Services;

public class AuthService(IMediator mediator, IJwtTokenService jwtTokenService) : IAuthService
{
    public Task<int> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default)
        => mediator.Send(new RegisterCommand(request.FullName, request.Email, request.Password), cancellationToken);

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        var user = await mediator.Send(new LoginCommand(request.Email, request.Password), cancellationToken);
        var (token, expiresAt) = jwtTokenService.CreateToken(user);
        return new AuthResponseDto(token, expiresAt, user.Email, user.FullName, user.Role);
    }
}