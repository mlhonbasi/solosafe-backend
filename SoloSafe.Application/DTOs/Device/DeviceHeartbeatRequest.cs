using System.ComponentModel.DataAnnotations;

namespace SoloSafe.Application.DTOs.Device
{
    /// <summary>NodeMCU periyodik durum bildirimi.</summary>
    public record DeviceHeartbeatRequest(
        [Required, Range(0, 100)] int BatteryLevel,
        bool IsPhoneConnected,
        bool IsAlarmActive
    );

}
