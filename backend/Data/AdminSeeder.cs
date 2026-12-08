using amazon.Features.Users.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace amazon.Data;

public static class AdminSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        var passwordHasher = scope.ServiceProvider
            .GetRequiredService<IPasswordHasher<Users>>();

        var configuration = scope.ServiceProvider
            .GetRequiredService<IConfiguration>();

        var fullName = configuration["AdminSeed:FullName"]
                       ?? throw new InvalidOperationException(
                           "Admin name is missing.");

        var email = configuration["AdminSeed:Email"]
                    ?? throw new InvalidOperationException(
                        "Admin email is missing.");

        var password = configuration["AdminSeed:Password"]
                       ?? throw new InvalidOperationException(
                           "Admin password is missing.");

        var normalizedEmail = email.Trim().ToLowerInvariant();

        // Check whether Admin already exists
        var existingAdmin = await context.Users
            .AnyAsync(u => u.Email == normalizedEmail);

        if (existingAdmin)
            return;

        // Create Admin account
        var admin = new Users
        {
            FullName = fullName,
            Email = normalizedEmail,
            Role = "Admin",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        // Hash Admin password
        admin.PasswordHash = passwordHasher.HashPassword(
            admin,
            password
        );

        // Save Admin to database
        context.Users.Add(admin);

        await context.SaveChangesAsync();
    }
}