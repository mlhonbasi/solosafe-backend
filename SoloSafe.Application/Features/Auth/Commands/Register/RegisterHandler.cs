using MediatR;
using SoloSafe.Application.Common.Auth;
using SoloSafe.Application.Common.Errors;
using SoloSafe.Application.Common.Results;
using SoloSafe.Application.DTOs.Auth;
using SoloSafe.Domain.Entities;
using SoloSafe.Domain.Enums;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Features.Auth.Commands.Register
{
    public class RegisterHandler(
        IUserRepository userRepository, 
        IAuthTokenIssuer authTokenIssuer) : IRequestHandler<RegisterCommand, Result<AuthResponse>>
    {
        public async Task<Result<AuthResponse>> Handle(RegisterCommand command, CancellationToken ct)
        {
            var normalizedEmail = command.Email.ToLower();

            var existing = await userRepository.GetByEmailAsync(normalizedEmail, ct);
            if (existing is not null)
                return Result<AuthResponse>.Failure(AuthErrors.EmailAlreadyExists);

            var user = new User
            {
                FullName = command.FullName,
                Email = normalizedEmail,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(command.Password),
                PhoneNumber = command.PhoneNumber,
                Role = UserRole.DeviceOwner
            };

            await userRepository.CreateAsync(user, ct);

            var response = await authTokenIssuer.IssueAsync(user,ct);
            return Result<AuthResponse>.Success(response);
        }
    }
}
