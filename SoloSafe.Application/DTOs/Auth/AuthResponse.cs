using SoloSafe.Application.DTOs.Users;

namespace SoloSafe.Application.DTOs.Auth
{
    public record AuthResponse(
        string AccessToken,
        string RefreshToken,
        UserDto User
    );
}
