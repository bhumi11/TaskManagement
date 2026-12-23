using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Infrastructure.Contracts;
using TaskManagement.Infrastructure.Entities;
using TaskManagement.Resources.Exceptions;

namespace TaskManagement.Command.Auth;

public class LoginCommandHandler(IUnitOfWork unitOfWork, IPasswordHasher<User> passwordHasher)
    : IRequestHandler<LoginCommand, User>
{
    public async Task<User> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await unitOfWork.Users.Query()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);

        // Same message for both cases: do not reveal whether the email exists
        if (user is null || !PasswordMatches(user, request.Password))
            throw new UnauthorizedException("Invalid email or password.");

        return user;
    }

    private bool PasswordMatches(User user, string password)
    {
        try
        {
            return passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password)
                != PasswordVerificationResult.Failed;
        }
        catch (FormatException)
        {
            return false; // the SQL seed user has a placeholder, not a real hash
        }
    }
}