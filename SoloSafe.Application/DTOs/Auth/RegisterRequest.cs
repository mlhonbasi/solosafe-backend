using System.ComponentModel.DataAnnotations;

namespace SoloSafe.Application.DTOs.Auth
{
    public record RegisterRequest(
        [Required, MaxLength(128)] string FullName,
        [Required, EmailAddress] string Email,
        [Required, MinLength(8)] string Password,
        [Phone] string PhoneNumber
    );
}
