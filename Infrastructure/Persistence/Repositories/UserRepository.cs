using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class UserRepository(ApplicationDbContext context) : IUserRepository
{
    public async Task<IEnumerable<User>> GetUsersByIdsAsync(List<int> ids)
    {
        return await context.Users.Where(user => ids.Any(id => id == user.Id)).ToListAsync();
    }
    
    public async Task CreateAsync(User user)
    {
        await context.Users.AddAsync(user);
    }

    public async Task<User?> FindByEmailAsync(string email)
    {
        return await context.Users.FirstOrDefaultAsync(user => user.Email == email);
    }

    public async Task<bool> ExistsByEmailAsync(string email)
    {
        return await context.Users.AnyAsync(user => user.Email == email);
    }
}
