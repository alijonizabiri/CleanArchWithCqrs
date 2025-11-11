using Application.Common.Security;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Seeds;

public class DefaultUsers
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        var admin = await context.Users.FirstOrDefaultAsync(user => user.Email == "alijonzabirov20@gmail.com");
        
        if (admin != null)  return;
        
        var passwordHash = PasswordHasher.HashPassword("admin123");

        var newUser = new User
        {
            Email = "alijonzabirov20@gmail.com",
            Role = Role.Admin,
            PasswordHash = passwordHash,
        };
        await context.Users.AddAsync(newUser);
        await context.SaveChangesAsync();
    }
}
