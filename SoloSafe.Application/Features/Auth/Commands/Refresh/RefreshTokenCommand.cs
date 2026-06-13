using MediatR;
using SoloSafe.Application.DTOs.Auth;

namespace SoloSafe.Application.Features.Auth.Commands.Refresh
{
    public record RefreshTokenCommand(string Token) : IRequest<AuthResponse>;
}
