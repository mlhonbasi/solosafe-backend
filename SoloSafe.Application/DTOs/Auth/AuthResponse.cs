using SoloSafe.Application.DTOs.Users;

namespace SoloSafe.Application.DTOs.Auth
{
    public record AuthResponse(
        string Token,
        UserDto User
    );
}
