using SoloSafe.Domain.Entities;

namespace SoloSafe.Domain.Interfaces
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken> CreateAsync(RefreshToken token, CancellationToken ct = default);
        Task<RefreshToken?> GetByHashAsync(string hash, CancellationToken ct = default);
        Task RevokeAsync(RefreshToken token, CancellationToken ct = default);
        Task RevokeAllForUserAsync(Guid userId, CancellationToken ct = default);

    }
}
