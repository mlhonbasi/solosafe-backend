using System.ComponentModel.DataAnnotations;

namespace SoloSafe.Application.DTOs.Device
{
    public record RegisterDeviceRequest(
        [Required, MaxLength(64)] string DeviceIdentifier,
        [Required, MaxLength(128)] string Name,
        string? AddressText,
        double? Latitude,
        double? Longitude,
        string? AccessNotes
    );
}
