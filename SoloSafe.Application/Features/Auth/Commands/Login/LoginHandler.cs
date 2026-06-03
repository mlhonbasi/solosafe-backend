using MediatR;
using SoloSafe.Application.DTOs.Auth;
using SoloSafe.Application.Extensions;
using SoloSafe.Application.Interfaces;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Features.Auth.Commands.Login
{
    public class LoginHandler(IUserRepository userRepository, ITokenService tokenService) : IRequestHandler<LoginCommand, AuthResponse>
    {
        public async Task<AuthResponse> Handle(LoginCommand req, CancellationToken ct = default)
        {
            var user = await userRepository.GetByEmailAsync(req.Email, ct)
                ?? throw new UnauthorizedAccessException("Geçersiz e-posta veya parola.");

            if (!BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Geçersiz e-posta veya parola.");

            return new AuthResponse(tokenService.GenerateToken(user), user.ToDto());
        }
    }
}
