using MediatR;
using SoloSafe.Application.Common.Results;
using SoloSafe.Application.DTOs.Auth;

namespace SoloSafe.Application.Features.Auth.Commands.Login
{
    public record LoginCommand(
        string Email,
        string Password) : IRequest<Result<AuthResponse>>;
}
