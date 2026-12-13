using Amtlis.Common.Constants;
using Amtlis.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Amtlis.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        await dbContext.Database.MigrateAsync();

        var adminEmail = "admin@amtlis.com";
        var adminExists = await dbContext.Users.AnyAsync(u => u.Email == adminEmail);

        if (!adminExists)
        {
            var adminUser = new User
            {
                Id = Guid.NewGuid(),
                Email = adminEmail,
                DisplayName = "AMTLIS Admin",
                Role = AppRoles.Admin,
                CreatedAt = DateTime.UtcNow
            };
            adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, "Admin123!");

            var adminChannel = new Channel
            {
                Id = Guid.NewGuid(),
                UserId = adminUser.Id,
                Name = "AMTLIS Official",
                Handle = "amtlis_admin",
                Bio = "Official AMTLIS channel",
                AccentColorHex = "#6366F1",
                CreatedAt = DateTime.UtcNow
            };

            dbContext.Users.Add(adminUser);
            dbContext.Channels.Add(adminChannel);
            await dbContext.SaveChangesAsync();
        }
    }
}
