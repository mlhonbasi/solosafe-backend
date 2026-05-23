using System.ComponentModel.DataAnnotations;

namespace SoloSafe.Application.DTOs.Alarms
{
    public record TriggerAlarmRequest(
        [Required] string DeviceIdentifier,
        [Required] float ShakeIntensity
    );
}
