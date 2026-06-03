using MediatR;
using SoloSafe.Application.DTOs.Auth;
using SoloSafe.Application.Extensions;
using SoloSafe.Application.Interfaces;
using SoloSafe.Domain.Entities;
using SoloSafe.Domain.Enums;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Features.Auth.Commands.Register
{
    public class RegisterHandler(IUserRepository userRepository, ITokenService  tokenService) : IRequestHandler<RegisterCommand, AuthResponse>
    {
        public async Task<AuthResponse> Handle(RegisterCommand req, CancellationToken ct = default)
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
    }
}
