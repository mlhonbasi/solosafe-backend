using MediatR;
using SoloSafe.Application.DTOs.Auth;

namespace SoloSafe.Application.Features.Auth.Commands.Login
{
    public record LoginCommand(
        string Email,
        string Password) : 
        IRequest<AuthResponse> { }
}
