using MediatR;
using SoloSafe.Application.Common.Results;
using SoloSafe.Application.DTOs.Auth;

namespace SoloSafe.Application.Features.Auth.Commands.Refresh
{
    public record RefreshTokenCommand(string Token) : IRequest<Result<AuthResponse>>;
}
