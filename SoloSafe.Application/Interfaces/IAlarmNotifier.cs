using SoloSafe.Application.DTOs.Alarms;
using SoloSafe.Application.DTOs.Device;

namespace SoloSafe.Application.Interfaces
{
    /// <summary>
    /// Gerçek zamanlı bildirim soyutlaması.
    /// Application katmanı SignalR'ı doğrudan bilmez — sadece bu kontratı bilir.
    /// </summary>
    public interface IAlarmNotifier
    {
        Task NotifyAlarmTriggeredAsync(string userId, AlarmDto alarm, CancellationToken ct = default);
        Task NotifyDeviceStatusAsync(string userId, DeviceDto device, CancellationToken ct = default);
    }
}
