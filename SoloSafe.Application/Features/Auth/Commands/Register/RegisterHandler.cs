using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using SoloSafe.Application.Common.Auth;
using SoloSafe.Application.Common.Errors;
using SoloSafe.Application.Common.Results;
using SoloSafe.Application.Common.Settings;
using SoloSafe.Application.DTOs.Auth;
using SoloSafe.Application.Extensions;
using SoloSafe.Application.Interfaces;
using SoloSafe.Domain.Entities;
using SoloSafe.Domain.Enums;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Features.Auth.Commands.Register
{
    public class RegisterHandler(
        IUserRepository userRepository, 
        IAuthTokenIssuer authTokenIssuer) : IRequestHandler<RegisterCommand, Result<AuthResponse>>
    {
        public async Task<Result<AuthResponse>> Handle(RegisterCommand req, CancellationToken ct)
        {
            var normalizedEmail = req.Email.ToLower();

            var existing = await userRepository.GetByEmailAsync(normalizedEmail, ct);
            if (existing is not null)
                return Result<AuthResponse>.Failure(AuthErrors.EmailAlreadyExists);

            var user = new User
            {
                FullName = req.FullName,
                Email = normalizedEmail,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
                PhoneNumber = req.PhoneNumber,
                Role = UserRole.DeviceOwner
            };

            await userRepository.CreateAsync(user, ct);

            var response = await authTokenIssuer.IssueAsync(user,ct);
            return Result<AuthResponse>.Success(response);
        }
    }
}
