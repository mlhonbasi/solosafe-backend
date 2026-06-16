using Microsoft.EntityFrameworkCore;
using SoloSafe.Domain.Entities;
using SoloSafe.Domain.Interfaces;
using SoloSafe.Infrastructure.Data;

namespace SoloSafe.Infrastructure.Repositories
{
    public class UserRepository(AppDbContext dbContext) : IUserRepository
    {
        public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
            => dbContext.Users.FirstOrDefaultAsync(u => u.Id == id && u.IsActive, ct);

        public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
            => await dbContext.Users.FirstOrDefaultAsync(u => u.Email == email.ToLower() && u.IsActive && !u.IsDeleted, ct);

        public async Task<User> CreateAsync(User user, CancellationToken ct = default)
        {
            await dbContext.Users.AddAsync(user, ct);
            await dbContext.SaveChangesAsync(ct);
            return user;
        }
    }
}
