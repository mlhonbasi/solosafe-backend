using MediatR;
using SoloSafe.Application.Common.Results;
using SoloSafe.Application.DTOs.Auth;

namespace SoloSafe.Application.Features.Auth.Commands.Register
{
    public record RegisterCommand(
        string FullName,
        string Email,
        string Password,
        string PhoneNumber) : IRequest<Result<AuthResponse>>;
}
