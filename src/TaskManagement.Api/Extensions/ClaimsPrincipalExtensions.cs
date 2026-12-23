using System.Security.Claims;
using TaskManagement.Api.Models;
using TaskManagement.Resources.Exceptions;

namespace TaskManagement.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static UserContext GetUserContext(this ClaimsPrincipal user)
    {
        if (!int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id))
            throw new UnauthorizedException("The token has no valid user id.");

        return new UserContext(
            id,
            user.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
            user.FindFirstValue(ClaimTypes.Role) ?? string.Empty);
    }
}