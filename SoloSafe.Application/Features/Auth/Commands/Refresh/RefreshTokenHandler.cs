using MediatR;
using SoloSafe.Application.Common.Auth;
using SoloSafe.Application.Common.Errors;
using SoloSafe.Application.Common.Results;
using SoloSafe.Application.DTOs.Auth;
using SoloSafe.Application.Interfaces;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Features.Auth.Commands.Refresh
{
    public class RefreshTokenHandler(
        IRefreshTokenRepository refreshTokenRepository,
        IUserRepository userRepository,
        IAuthTokenIssuer authTokenIssuer,
        ITokenService tokenService) : IRequestHandler<RefreshTokenCommand, Result<AuthResponse>>
    {
        public async Task<Result<AuthResponse>> Handle(RefreshTokenCommand command, CancellationToken ct)
        {
            var hash = tokenService.HashRefreshToken(command.Token);

            var existing = await refreshTokenRepository.GetByHashAsync(hash, ct);

            if (existing is null || !existing.IsUsable)
            {
                if (existing is not null && existing.IsRevoked)
                {
                    await refreshTokenRepository.RevokeAllForUserAsync(existing.UserId, ct);
                }
                return Result<AuthResponse>.Failure(AuthErrors.InvalidRefreshToken);
            }
                
            var user = await userRepository.GetByIdAsync(existing.UserId, ct);
            
            if(user is null)
                return Result<AuthResponse>.Failure(AuthErrors.InvalidRefreshToken);

            await refreshTokenRepository.RevokeAsync(existing, ct);

            var response = await authTokenIssuer.IssueAsync(user, ct);
            return Result<AuthResponse>.Success(response);

        }
    }
}
