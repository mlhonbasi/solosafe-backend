using Microsoft.Extensions.Options;
using SoloSafe.Application.Common.Settings;
using SoloSafe.Application.DTOs.Auth;
using SoloSafe.Application.Extensions;
using SoloSafe.Application.Interfaces;
using SoloSafe.Domain.Entities;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Common.Auth
{
    public class AuthTokenIssuer(
        IRefreshTokenRepository refreshTokenRepository, 
        ITokenService tokenService, 
        IOptions<JwtSettings> jwtSettings) : IAuthTokenIssuer
    {
        private readonly JwtSettings _jwtSettings = jwtSettings.Value;
        public async Task<AuthResponse> IssueAsync(User user, CancellationToken ct = default)
        {
            var accessToken = tokenService.GenerateToken(user);
            var (plainToken, tokenHash) = tokenService.GenerateRefreshToken();

            var refreshToken = new RefreshToken()
            {
                UserId = user.Id,
                TokenHash = tokenHash,
                ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiresInDays)
            };

            await refreshTokenRepository.CreateAsync(refreshToken, ct);

            return new AuthResponse(accessToken, plainToken, user.ToDto());
        }
    }
}
