using SoloSafe.Domain.Enums;

namespace SoloSafe.Application.DTOs.Alarms
{
    public record AlarmDto(
        Guid Id,
        Guid DeviceId,
        string DeviceName,
        float ShakeIntensity,
        AlarmStatus Status,
        DateTime TriggeredAt,
        DateTime? ResolvedAt,
        string? Notes
    );
}
