using Microsoft.EntityFrameworkCore;
using SoloSafe.Domain.Entities;
using SoloSafe.Domain.Interfaces;
using SoloSafe.Infrastructure.Data;
using System.Formats.Asn1;

namespace SoloSafe.Infrastructure.Repositories
{
    public class RefreshTokenRepository(AppDbContext dbContext) : IRefreshTokenRepository
    {
        public async Task<RefreshToken> CreateAsync (RefreshToken refreshToken, CancellationToken ct = default)
        {
            await dbContext.AddAsync(refreshToken);
            await dbContext.SaveChangesAsync(ct);
            return refreshToken;
        }

        public async Task<RefreshToken?> GetByHashAsync (string hash, CancellationToken ct = default)
        
            => await dbContext.RefreshTokens.FirstOrDefaultAsync(x => x.TokenHash == hash, ct);
        
        public async Task RevokeAsync (RefreshToken token,  CancellationToken ct = default)
        {
            if (token.RevokedAt.HasValue) return;

            token.RevokedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync(ct);
        }

        public async Task RevokeAllForUserAsync(Guid userId, CancellationToken ct = default)
        {
            await dbContext.RefreshTokens
                .Where(x => x.UserId == userId && x.RevokedAt == null)
                .ExecuteUpdateAsync(
                    s => s.SetProperty(x => x.RevokedAt, DateTime.UtcNow),
                    ct);
        }
    }
}
