namespace SoloSafe.Application.DTOs.Device
{
    public record NearbyDeviceDto(
        Guid Id,
        string Name,
        string? AddressText,
        double Latitude,
        double Longitude,
        string? AccessNotes,
        string OwnerName,
        string OwnerPhone,
        DateTime? LastSeenAt,
        bool IsAlarmActive,
        int BatteryLevel,
        double DistanceKm
    );
}
