using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Infrastructure.Contracts;
using TaskManagement.Infrastructure.Entities;

namespace TaskManagement.Api.Extensions;

public static class AdminSeeder
{
    public static async Task SeedAdminAsync(this WebApplication app)
    {
        var email = app.Configuration["AdminSeed:Email"];
        var password = app.Configuration["AdminSeed:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return;

        // IUnitOfWork is Scoped, and there is no HTTP request at startup, so create a scope
        using var scope = app.Services.CreateScope();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        // Check by email, not role: the SQL script already added an Admin that cannot log in
        if (await unitOfWork.Users.Query().AnyAsync(u => u.Email == email))
            return;

        var admin = new User
        {
            FullName = "Administrator",
            Email = email,
            Role = "Admin",
            CreatedAt = DateTime.UtcNow
        };
        admin.PasswordHash = hasher.HashPassword(admin, password);

        await unitOfWork.Users.AddAsync(admin);
        await unitOfWork.SaveChangesAsync();
    }
}