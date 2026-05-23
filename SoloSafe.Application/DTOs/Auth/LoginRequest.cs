using System.ComponentModel.DataAnnotations;

namespace SoloSafe.Application.DTOs.Auth
{
    public record LoginRequest(
        [Required, EmailAddress] string Email,
        [Required] string Password
    );

}
