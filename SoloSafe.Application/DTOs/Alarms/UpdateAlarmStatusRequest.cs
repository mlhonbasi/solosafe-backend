using SoloSafe.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace SoloSafe.Application.DTOs.Alarms
{
    public record UpdateAlarmStatusRequest(
        [Required] AlarmStatus Status,
        string? Notes
    );
}
