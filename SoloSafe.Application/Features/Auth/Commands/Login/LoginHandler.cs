using MediatR;
using SoloSafe.Application.Common.Auth;
using SoloSafe.Application.Common.Errors;
using SoloSafe.Application.Common.Results;
using SoloSafe.Application.DTOs.Auth;
using SoloSafe.Domain.Interfaces;

namespace SoloSafe.Application.Features.Auth.Commands.Login
{
    public class LoginHandler(
        IUserRepository userRepository, 
        IAuthTokenIssuer authTokenIssuer) : IRequestHandler<LoginCommand, Result<AuthResponse>>
    {
        public async Task<Result<AuthResponse>> Handle(LoginCommand command, CancellationToken ct)
        {
            var user = await userRepository.GetByEmailAsync(command.Email, ct);

            if (user is null)
                return Result<AuthResponse>.Failure(AuthErrors.InvalidCredentials);

            if (!BCrypt.Net.BCrypt.Verify(command.Password, user.PasswordHash))
                return Result<AuthResponse>.Failure(AuthErrors.InvalidCredentials);

            var response = await authTokenIssuer.IssueAsync(user, ct);
            return Result<AuthResponse>.Success(response);
        }
    }
}
