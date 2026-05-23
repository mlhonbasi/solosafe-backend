using Microsoft.AspNetCore.SignalR;
using SoloSafe.Application.DTOs.Alarms;
using SoloSafe.Application.DTOs.Device;
using SoloSafe.Application.Interfaces;
using SoloSafe.Infrastructure.Hubs;

namespace SoloSafe.Infrastructure.Services
{
    /// <summary>
    /// IAlarmNotifier'ın SignalR implementasyonu.
    /// </summary>
    public class SignalRAlarmNotifier(IHubContext<AlarmHub> hub) : IAlarmNotifier
    {
        public Task NotifyAlarmTriggeredAsync(
            string userId, AlarmDto alarm, CancellationToken ct = default)
            => hub.Clients.Group($"user_{userId}")
                  .SendAsync("AlarmTriggered", alarm, ct);

        public Task NotifyDeviceStatusAsync(
            string userId, DeviceDto device, CancellationToken ct = default)
            => hub.Clients.Group($"user_{userId}")
                  .SendAsync("DeviceStatusUpdated", device, ct);
    }
}