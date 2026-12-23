using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Infrastructure.Contracts;
using TaskManagement.Infrastructure.Entities;
using TaskManagement.Resources.Exceptions;

namespace TaskManagement.Command.Auth;

public class RegisterCommandHandler(IUnitOfWork unitOfWork, IPasswordHasher<User> passwordHasher)
    : IRequestHandler<RegisterCommand, int>
{
    public async Task<int> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var emailTaken = await unitOfWork.Users.Query()
            .AnyAsync(u => u.Email == request.Email, cancellationToken);
        if (emailTaken)
            throw new ConflictException("Email is already registered.");

        var user = new User
        {
            FullName = request.FullName,
            Email = request.Email,
            Role = "User",                 // never accept the role from the client
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        await unitOfWork.Users.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return user.Id;
    }
}