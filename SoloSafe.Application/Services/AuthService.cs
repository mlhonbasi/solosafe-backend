using SoloSafe.Application.DTOs.Auth;
using SoloSafe.Application.Extensions;
using SoloSafe.Application.Interfaces;
using SoloSafe.Domain.Entities;
using SoloSafe.Domain.Enums;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Services
{
    public class AuthService(IUserRepository userRepository, ITokenService tokenService): IAuthService
    {
        public async Task<AuthResponse> RegisterAsync(RegisterRequest req, CancellationToken ct = default)
        {
            var existing = await userRepository.GetByEmailAsync(req.Email, ct);
            if (existing is not null)
                throw new InvalidOperationException("Bu e-posta adresi zaten kayıtlı.");

            var user = new User
            {
                FullName = req.FullName,
                Email = req.Email.ToLower(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
                PhoneNumber = req.PhoneNumber,
                Role = UserRole.DeviceOwner
            };

            await userRepository.CreateAsync(user, ct);
            return new AuthResponse(tokenService.GenerateToken(user), user.ToDto());
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest req, CancellationToken ct = default)
        {
            var user = await userRepository.GetByEmailAsync(req.Email, ct)
                ?? throw new UnauthorizedAccessException("Geçersiz e-posta veya parola.");

            if (!BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Geçersiz e-posta veya parola.");

            return new AuthResponse(tokenService.GenerateToken(user), user.ToDto());
        }
    }
}
