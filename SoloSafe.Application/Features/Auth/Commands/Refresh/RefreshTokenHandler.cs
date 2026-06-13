using MediatR;
using SoloSafe.Application.Common.Auth;
using SoloSafe.Application.DTOs.Auth;
using SoloSafe.Application.Interfaces;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Features.Auth.Commands.Refresh
{
    public class RefreshTokenHandler(
        IRefreshTokenRepository refreshTokenRepository,
        IUserRepository userRepository,
        IAuthTokenIssuer authTokenIssuer,
        ITokenService tokenService) : IRequestHandler<RefreshTokenCommand, AuthResponse>
    {
        public async Task<AuthResponse> Handle(RefreshTokenCommand command, CancellationToken ct)
        {
            var hash = tokenService.HashRefreshToken(command.Token);

            var existing = await refreshTokenRepository.GetByHashAsync(hash, ct);

            if (existing is null || !existing.IsUsable)
                throw new UnauthorizedAccessException("Geçersiz veya süresi dolmuş token.");

            var user = await userRepository.GetByIdAsync(existing.UserId, ct)
            ?? throw new UnauthorizedAccessException("Geçersiz veya süresi dolmuş token.");

            await refreshTokenRepository.RevokeAsync(existing, ct);
            return await authTokenIssuer.IssueAsync(user, ct);

        }
    }
}
