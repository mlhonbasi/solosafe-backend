namespace SoloSafe.Application.DTOs.Device
{
    public record UpdateDeviceDto(
        string? Name,
        string? AddressText,
        double? Latitude,
        double? Longitude,
        string? AccessNotes) { }
}
