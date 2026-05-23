using SoloSafe.Domain.Enums;

namespace SoloSafe.Application.DTOs.Users
{
    public record UserDto(
        Guid Id,
        string FullName,
        string Email,
        string PhoneNumber,
        UserRole Role,
        DateTime CreatedAt
    );
}
