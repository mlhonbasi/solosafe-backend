using SoloSafe.Application.DTOs.Alarms;
using SoloSafe.Application.DTOs.Common;

namespace SoloSafe.Application.Interfaces
{
    public interface IAlarmService
    {
        Task<AlarmDto> TriggerAlarmAsync(TriggerAlarmRequest req,Guid ownerId,Guid? authorizedDeviceId, CancellationToken ct = default);
        Task<PagedResult<AlarmDto>> GetAlarmsAsync(Guid? deviceId, int page, int pageSize, CancellationToken ct = default);
        Task<AlarmDto> UpdateStatusAsync(Guid alarmId, Guid callerId, UpdateAlarmStatusRequest req, CancellationToken ct = default);
    }
}
