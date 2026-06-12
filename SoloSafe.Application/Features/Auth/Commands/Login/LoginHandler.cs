using MediatR;
using Microsoft.Extensions.Configuration;
using SoloSafe.Application.Common.Auth;
using SoloSafe.Application.DTOs.Auth;
using SoloSafe.Application.Extensions;
using SoloSafe.Application.Interfaces;
using SoloSafe.Domain.Entities;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Features.Auth.Commands.Login
{
    public class LoginHandler(
        IUserRepository userRepository, 
        IAuthTokenIssuer authTokenIssuer) : IRequestHandler<LoginCommand, AuthResponse>
    {
        public async Task<AuthResponse> Handle(LoginCommand req, CancellationToken ct)
        {
            var user = await userRepository.GetByEmailAsync(req.Email, ct)
                ?? throw new UnauthorizedAccessException("Geçersiz e-posta veya parola.");

            if (!BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Geçersiz e-posta veya parola.");

           return await authTokenIssuer.IssueAsync(user, ct);
        }
    }
}
