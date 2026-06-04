namespace SoloSafe.Application.DTOs.Device
{
    public record DeviceDto(
        Guid Id,
        string DeviceIdentifier,
        string Name,
        bool IsActive,
        int BatteryLevel,
        bool IsPhoneConnected,
        bool IsAlarmActive,
        DateTime? LastSeenAt,
        DateTime RegisteredAt,
        string? AddressText,
        double? Latitude,
        double? Longitude,
        string? AccessNotes
    );
}
